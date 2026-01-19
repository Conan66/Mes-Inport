using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using solo_mes_report.Utils;

namespace solo_mes_report.MesCommunication
{
    /// <summary>
    /// MES客户端类，用于处理与MES服务器的SOAP通信和连接管理
    /// </summary>
    public class MesClient : IMesClient
    {
        // HTTP客户端实例
        private readonly HttpClient _httpClient;
        // MES服务器URL
        private string _serverUrl;
        // 连接状态
        private bool _isConnected = false;
        // 连接检查间隔（毫秒）
        private int _connectionCheckInterval;
        // 重试次数
        private int _retryCount;
        // 重试间隔（毫秒）
        private int _retryInterval;
        // 请求超时时间（毫秒）
        private int _timeout;
        
        // WSDL管理器实例
        private readonly WSDLManager? _wsdlManager;
        // 是否使用WSDL
        private readonly bool _useWSDL;
        
        // 连接检查取消令牌源
        private CancellationTokenSource? _connectionCheckCts;
        
        // 日志管理器实例（用于替换Console.WriteLine）
        private readonly solo_mes_report.Logging.LogManager _logger;
        
        /// <summary>
        /// 连接状态变更事件
        /// </summary>
        public event EventHandler<bool>? ConnectionStatusChanged;
        
        /// <summary>
        /// 获取当前连接状态
        /// </summary>
        public bool IsConnected => _isConnected;
        
        /// <summary>
        /// 构造函数，初始化MES客户端
        /// </summary>
        /// <param name="serverUrl">MES服务器URL</param>
        /// <param name="timeout">请求超时时间（毫秒）</param>
        /// <param name="connectionCheckInterval">连接检查间隔（毫秒）</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="retryInterval">重试间隔（毫秒）</param>
        /// <param name="testWSDLPath">测试环境WSDL路径</param>
        /// <param name="productionWSDLPath">生产环境WSDL路径</param>
        /// <param name="useProduction">是否使用生产环境</param>
        /// <param name="logger">日志管理器实例</param>
        public MesClient(string serverUrl, int timeout = 30000, int connectionCheckInterval = 60000, int retryCount = 3, int retryInterval = 1000, string testWSDLPath = null, string productionWSDLPath = null, bool useProduction = false, solo_mes_report.Logging.LogManager? logger = null)
        {
            _timeout = timeout;
            _connectionCheckInterval = connectionCheckInterval;
            _retryCount = retryCount;
            _retryInterval = retryInterval;
            
            // 初始化日志管理器（如果为null，创建一个默认实例）
            _logger = logger ?? new solo_mes_report.Logging.LogManager();
            
            // 初始化HTTP客户端
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMilliseconds(timeout);
            
            // 设置默认请求头
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "MESCollector/1.0");
            
            // 初始化WSDL管理器（如果提供了WSDL路径）
            if (!string.IsNullOrEmpty(testWSDLPath) && !string.IsNullOrEmpty(productionWSDLPath))
            {
                _useWSDL = true;
                _wsdlManager = new WSDLManager(testWSDLPath, productionWSDLPath, useProduction);
                // 如果提供了WSDL，优先使用WSDL中的服务URL
                _serverUrl = _wsdlManager.GetServiceUrl();
            }
            else
            {
                _useWSDL = false;
                _serverUrl = serverUrl;
            }
        }
        
        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="serverUrl">MES服务器URL</param>
        /// <param name="timeout">请求超时时间（毫秒）</param>
        /// <param name="connectionCheckInterval">连接检查间隔（毫秒）</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="retryInterval">重试间隔（毫秒）</param>
        public void UpdateConfig(
            string serverUrl,
            int timeout = 30000,
            int connectionCheckInterval = 60000,
            int retryCount = 3,
            int retryInterval = 1000)
        {
            // 如果使用WSDL，保留WSDL中的服务URL，否则使用传入的URL
            if (!_useWSDL)
            {
                _serverUrl = serverUrl;
            }
            
            _timeout = timeout;
            _connectionCheckInterval = connectionCheckInterval;
            _retryCount = retryCount;
            _retryInterval = retryInterval;
            
            // 更新HTTP客户端超时设置
            _httpClient.Timeout = TimeSpan.FromMilliseconds(timeout);
        }
        
        /// <summary>
        /// 切换WSDL环境
        /// </summary>
        /// <param name="useProduction">是否使用生产环境</param>
        public void SwitchWSDLEnvironment(bool useProduction)
        {
            if (_useWSDL && _wsdlManager != null)
            {
                _wsdlManager.SwitchEnvironment(useProduction);
                // 更新服务URL
                _serverUrl = _wsdlManager.GetServiceUrl();
            }
        }
        
        /// <summary>
        /// 检查与MES服务器的连接状态
        /// </summary>
        /// <returns>连接是否成功</returns>
        public async Task<bool> CheckConnectionAsync()
        {
            try
            {
                // 使用HTTP HEAD请求检查连接
                bool httpConnected = await Utils.Utils.CheckHttpConnectionAsync(_serverUrl);
                
                // 如果HTTP连接成功，尝试提取主机和端口进行TCP检查
                if (httpConnected && Utils.Utils.ExtractHostAndPort(_serverUrl, out string host, out int port))
                {
                    bool tcpConnected = await Utils.Utils.CheckTcpConnectionAsync(host, port);
                    
                    UpdateConnectionStatus(httpConnected && tcpConnected);
                    return httpConnected && tcpConnected;
                }
                
                UpdateConnectionStatus(httpConnected);
                return httpConnected;
            }
            catch (Exception)
            {
                UpdateConnectionStatus(false);
                return false;
            }
        }
        
        /// <summary>
        /// 更新连接状态
        /// </summary>
        /// <param name="isConnected">新的连接状态</param>
        private void UpdateConnectionStatus(bool isConnected)
        {
            if (_isConnected != isConnected)
            {
                _isConnected = isConnected;
                // 触发连接状态变更事件
                ConnectionStatusChanged?.Invoke(this, isConnected);
            }
        }
        
        /// <summary>
        /// 发送SOAP请求到MES服务器
        /// </summary>
        /// <param name="soapAction">SOAP动作</param>
        /// <param name="soapBody">SOAP请求体</param>
        /// <returns>SOAP响应内容，发送失败返回null</returns>
        public async Task<string> SendSoapRequestAsync(string soapAction, string soapBody)
        {
            try
            {
                // 构建完整的SOAP信封
                string soapEnvelope = BuildSoapEnvelope(soapBody);
                
                // 创建HTTP请求内容
                var content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml");
                content.Headers.Add("SOAPAction", soapAction);
                
                // 发送请求并获取响应
                var response = await _httpClient.PostAsync(_serverUrl, content);
                response.EnsureSuccessStatusCode();
                
                // 读取响应内容
                string responseContent = await response.Content.ReadAsStringAsync();
                return responseContent;
            }
            catch (Exception)
            {
                // 发送失败，更新连接状态为断开
                UpdateConnectionStatus(false);
                return null;
            }
        }
        
        /// <summary>
        /// 构建SOAP信封
        /// </summary>
        /// <param name="soapBody">SOAP请求体</param>
        /// <returns>完整的SOAP信封</returns>
        private string BuildSoapEnvelope(string soapBody)
        {
            // 从WSDL获取服务命名空间（如果使用WSDL）
            string serviceNamespace = _useWSDL ? _wsdlManager!.GetServiceNamespace() : "http://service.cim.mes.com/";
            
            // 使用逐字字符串字面量和字符串拼接来构建SOAP信封
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                   "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
                   "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" " +
                   "xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" " +
                   $"xmlns:ser=\"{serviceNamespace}\">" +
                   "<soap:Body>" +
                   soapBody +
                   "</soap:Body>" +
                   "</soap:Envelope>";
        }
        
        /// <summary>
        /// 测试结果上报 - 调用EQP_MES_DATA_COLLECT_OUT接口
        /// </summary>
        /// <param name="testData">测试数据</param>
        /// <returns>接口调用是否成功</returns>
        public async Task<bool> ReportTestDataAsync(dynamic testData)
        {
            try
            {
                // 检查连接状态
                if (!_isConnected)
                {
                    if (!await CheckConnectionAsync())
                    {
                        _logger.Error($"测试结果上报失败：MES连接失败");
                        return false;
                    }
                }
                
                // 构建SOAP请求体
                string soapBody = BuildEqpMesDataCollectOutBody(testData);
                
                // SOAP动作
                string soapAction = "EQP_MES_DATA_COLLECT_OUT";
                
                // 发送请求 - 使用指数退避算法
                string response = await ExecuteWithExponentialBackoffAsync(
                    async () => await SendSoapRequestAsync(soapAction, soapBody),
                    _retryCount, 
                    _retryInterval);
                
                // 解析响应
                return ParseMesResponse(response);
            }
            catch (Exception ex)
            {
                // 记录详细错误信息
                _logger.Error($"测试结果上报失败：{ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// 使用指数退避算法执行异步操作
        /// </summary>
        /// <typeparam name="T">操作返回类型</typeparam>
        /// <param name="operation">要执行的异步操作</param>
        /// <param name="maxRetries">最大重试次数</param>
        /// <param name="initialDelayMs">初始延迟时间（毫秒）</param>
        /// <returns>操作结果</returns>
        private async Task<T> ExecuteWithExponentialBackoffAsync<T>(Func<Task<T>> operation, int maxRetries, int initialDelayMs)
        {
            int retryCount = 0;
            int delayMs = initialDelayMs;
            
            while (true)
            {
                try
                {
                    return await operation();
                }
                catch (Exception ex)
                {
                    retryCount++;
                    
                    if (retryCount > maxRetries)
                    {
                        _logger.Error($"操作执行失败，已达到最大重试次数 {maxRetries}", ex);
                        throw;
                    }
                    
                    // 使用指数退避算法计算延迟时间
                    delayMs = initialDelayMs * (int)Math.Pow(2, retryCount - 1);
                    _logger.Warn($"操作执行失败，将在 {delayMs} 毫秒后重试（第 {retryCount} 次重试）", ex);
                    
                    await Task.Delay(delayMs);
                }
            }
        }
        
        /// <summary>
        /// 构建EQP_MES_DATA_COLLECT_IN接口的SOAP请求体
        /// </summary>
        /// <param name="testData">测试数据</param>
        /// <returns>SOAP请求体</returns>
        private string BuildEqpMesDataCollectInBody(dynamic testData)
        {
            // 根据WSDL定义构建请求体
            return $@"<EQP_MES_DATA_COLLECT_IN xmlns=""http://service.cim.mes.com/"">
  <in0>
    <EQP_ID>{testData.EquipmentId}</EQP_ID>
    <PROD_MODEL>{testData.ProductModel}</PROD_MODEL>
    <TEST_ITEM>{testData.TestItem}</TEST_ITEM>
    <TEST_RESULT>{testData.TestResult}</TEST_RESULT>
    <TEST_VALUE>{testData.TestValue}</TEST_VALUE>
    <TEST_UNIT>{testData.TestUnit}</TEST_UNIT>
    <TEST_TIME>{testData.TestTime.ToString("yyyy-MM-dd HH:mm:ss")}</TEST_TIME>
  </in0>
</EQP_MES_DATA_COLLECT_IN>";
        }
        
        /// <summary>
        /// 解析EQP_MES_DATA_COLLECT_OUT接口的响应
        /// </summary>
        /// <param name="responseContent">SOAP响应内容</param>
        /// <returns>接口调用是否成功</returns>
        private bool ParseEqpMesDataCollectOutResponse(string responseContent)
        {
            try
            {
                if (string.IsNullOrEmpty(responseContent))
                {
                    return false;
                }
                
                // 解析XML响应
                XDocument doc = XDocument.Parse(responseContent);
                XNamespace ns = "http://service.cim.mes.com/";
                
                // 查找响应结果
                var result = doc.Descendants(ns + "return").FirstOrDefault();
                if (result != null)
                {
                    // 假设返回值为SUCCESS表示成功
                    return result.Value.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase);
                }
                
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// 设备过站验证 - 调用EQP_MES_DATA_COLLECT_IN接口
        /// </summary>
        /// <param name="testData">测试数据</param>
        /// <returns>接口调用是否成功</returns>
        public async Task<bool> EquipmentStationVerifyAsync(dynamic testData)
        {
            try
            {
                // 检查连接状态
                if (!_isConnected)
                {
                    if (!await CheckConnectionAsync())
                    {
                        _logger.Error($"设备过站验证失败：MES连接失败");
                        return false;
                    }
                }
                
                // 构建SOAP请求体
                string soapBody = BuildEqpMesDataCollectInBody(testData);
                
                // SOAP动作
                string soapAction = "EQP_MES_DATA_COLLECT_IN";
                
                // 发送请求 - 使用指数退避算法
                string response = await ExecuteWithExponentialBackoffAsync(
                    async () => await SendSoapRequestAsync(soapAction, soapBody),
                    _retryCount, 
                    _retryInterval);
                
                // 解析响应
                return ParseMesResponse(response);
            }
            catch (Exception ex)
            {
                // 记录详细错误信息
                _logger.Error($"设备过站验证失败：{ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// 构建EQP_MES_DATA_COLLECT_OUT接口的SOAP请求体（测试数据上报）
        /// </summary>
        /// <param name="testData">测试数据</param>
        /// <returns>SOAP请求体</returns>
        private string BuildEqpMesDataCollectOutBody(dynamic testData)
        {
            // 根据WSDL定义构建请求体
            return $@"<EQP_MES_DATA_COLLECT_OUT xmlns=""http://service.cim.mes.com/"">
  <in0>
    <EQP_ID>{testData.EquipmentId}</EQP_ID>
    <PROD_MODEL>{testData.ProductModel}</PROD_MODEL>
    <TEST_ITEM>{testData.TestItem}</TEST_ITEM>
    <TEST_RESULT>{testData.TestResult}</TEST_RESULT>
    <TEST_VALUE>{testData.TestValue}</TEST_VALUE>
    <TEST_UNIT>{testData.TestUnit}</TEST_UNIT>
    <TEST_TIME>{testData.TestTime.ToString("yyyy-MM-dd HH:mm:ss")}</TEST_TIME>
  </in0>
</EQP_MES_DATA_COLLECT_OUT>";
        }
        
        /// <summary>
        /// 解析MES响应
        /// </summary>
        /// <param name="responseContent">SOAP响应内容</param>
        /// <returns>接口调用是否成功</returns>
        private bool ParseMesResponse(string responseContent)
        {
            try
            {
                if (string.IsNullOrEmpty(responseContent))
                {
                    return false;
                }
                
                // 解析XML响应
                XDocument doc = XDocument.Parse(responseContent);
                XNamespace ns = "http://service.cim.mes.com/";
                
                // 查找响应结果
                var result = doc.Descendants(ns + "return").FirstOrDefault();
                if (result != null)
                {
                    // 假设返回值为SUCCESS表示成功
                    return result.Value.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase);
                }
                
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// 启动定时连接检查
        /// </summary>
        public async Task StartConnectionCheckAsync()
        {
            // 如果已经在运行，先停止
            if (_connectionCheckCts != null)
            {
                StopConnectionCheck();
            }
            
            // 创建新的取消令牌源
            _connectionCheckCts = new CancellationTokenSource();
            
            try
            {
                while (!_connectionCheckCts.Token.IsCancellationRequested)
                {
                    await CheckConnectionAsync();
                    // 等待指定的检查间隔，支持取消
                    await Task.Delay(_connectionCheckInterval, _connectionCheckCts.Token);
                }
            }
            catch (TaskCanceledException)
            {
                // 任务被取消，正常退出
            }
        }
        
        /// <summary>
        /// 停止定期检查连接状态
        /// </summary>
        public void StopConnectionCheck()
        {
            if (_connectionCheckCts != null)
            {
                // 取消连接检查
                _connectionCheckCts.Cancel();
                _connectionCheckCts.Dispose();
                _connectionCheckCts = null;
            }
        }

        /// <summary>
        /// 异步发送请求到MES服务器
        /// </summary>
        /// <param name="operation">操作名称</param>
        /// <param name="jsonData">JSON格式的数据</param>
        /// <returns>MES服务器响应</returns>
        public async Task<MesResponse> SendRequestAsync(string operation, string jsonData)
        {
            try
            {
                // 解析JSON数据
                JObject jsonObject = JObject.Parse(jsonData);
                
                // 验证JSON数据
                if (!ValidateJsonData(operation, jsonObject))
                {
                    return new MesResponse
                    {
                        Status = "ERROR",
                        Message = $"JSON数据验证失败：缺少必要字段",
                        ErrorCode = "JSON_VALIDATION_ERROR"
                    };
                }
                
                dynamic data = jsonObject;
                
                // 根据操作名称调用不同的方法
                switch (operation)
                {
                    case "EQP_MES_DATA_COLLECT_IN":
                        // 设备过站验证
                        bool inResult = await EquipmentStationVerifyAsync(data);
                        return new MesResponse
                        {
                            Status = inResult ? "SUCCESS" : "FAILED",
                            Message = inResult ? "设备过站验证成功" : "设备过站验证失败"
                        };
                    case "EQP_MES_DATA_COLLECT_OUT":
                        // 测试结果上报
                        bool outResult = await ReportTestDataAsync(data);
                        return new MesResponse
                        {
                            Status = outResult ? "SUCCESS" : "FAILED",
                            Message = outResult ? "测试结果上报成功" : "测试结果上报失败"
                        };
                    default:
                        return new MesResponse
                        {
                            Status = "ERROR",
                            Message = $"不支持的操作：{operation}",
                            ErrorCode = "UNSUPPORTED_OPERATION"
                        };
                }
            }
            catch (JsonException ex)
            {
                // JSON解析错误
                _logger.Error($"JSON解析错误：{ex.Message}", ex);
                return new MesResponse
                {
                    Status = "ERROR",
                    Message = $"JSON解析错误：{ex.Message}",
                    ErrorCode = "JSON_PARSE_ERROR"
                };
            }
            catch (Exception ex)
            {
                // 其他错误
                _logger.Error($"操作失败：{ex.Message}", ex);
                return new MesResponse
                {
                    Status = "ERROR",
                    Message = $"操作失败：{ex.Message}",
                    ErrorCode = "INTERNAL_ERROR"
                };
            }
        }
        
        /// <summary>
        /// 验证JSON数据是否包含必要字段
        /// </summary>
        /// <param name="operation">操作名称</param>
        /// <param name="jsonObject">JSON对象</param>
        /// <returns>验证结果</returns>
        private bool ValidateJsonData(string operation, JObject jsonObject)
        {
            try
            {
                switch (operation)
                {
                    case "EQP_MES_DATA_COLLECT_IN":
                        // 设备过站验证所需字段
                        var inRequiredFields = new[] { "TASKID", "PLANTNO", "LINENO", "SN", "STATION", "WORKTIME", "CREATEUSER" };
                        return inRequiredFields.All(field => jsonObject.ContainsKey(field));
                    case "EQP_MES_DATA_COLLECT_OUT":
                        // 测试结果上报所需字段
                        var outRequiredFields = new[] { "TASKID", "PLANTNO", "LINENO", "SN", "STATION", "WORKTIME", "MACHINETYPE", "MACHINENO", "ParameterName", "ParameterValue", "CREATEUSER" };
                        return outRequiredFields.All(field => jsonObject.ContainsKey(field));
                    default:
                        return true;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"JSON验证失败：{ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            // 停止连接检查
            StopConnectionCheck();
            
            // 释放HTTP客户端
            _httpClient?.Dispose();
        }
    }
}