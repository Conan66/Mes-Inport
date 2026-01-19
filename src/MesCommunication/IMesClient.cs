using System;
using System.Threading.Tasks;

namespace solo_mes_report.MesCommunication
{
    /// <summary>
    /// MES客户端接口
    /// 定义MES客户端的公共方法和属性
    /// </summary>
    public interface IMesClient : IDisposable
    {
        /// <summary>
        /// 获取当前连接状态
        /// </summary>
        bool IsConnected { get; }
        
        /// <summary>
        /// 连接状态变更事件
        /// </summary>
        event EventHandler<bool> ConnectionStatusChanged;
        
        /// <summary>
        /// 异步检查MES服务器连接状态
        /// </summary>
        /// <returns>连接是否成功</returns>
        Task<bool> CheckConnectionAsync();
        
        /// <summary>
        /// 开始定期检查连接状态
        /// </summary>
        Task StartConnectionCheckAsync();
        
        /// <summary>
        /// 停止定期检查连接状态
        /// </summary>
        void StopConnectionCheck();
        
        /// <summary>
        /// 更新MES客户端配置
        /// </summary>
        /// <param name="serverUrl">MES服务器URL</param>
        /// <param name="timeout">请求超时时间（毫秒）</param>
        /// <param name="connectionCheckInterval">连接检查间隔（毫秒）</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="retryInterval">重试间隔（毫秒）</param>
        void UpdateConfig(
            string serverUrl,
            int timeout = 30000,
            int connectionCheckInterval = 60000,
            int retryCount = 3,
            int retryInterval = 1000);
        
        /// <summary>
        /// 切换WSDL环境
        /// </summary>
        /// <param name="useProduction">是否使用生产环境WSDL</param>
        void SwitchWSDLEnvironment(bool useProduction);
        
        /// <summary>
        /// 异步发送SOAP请求到MES服务器
        /// </summary>
        /// <param name="operation">操作名称</param>
        /// <param name="jsonData">JSON格式的数据</param>
        /// <returns>MES服务器响应</returns>
        Task<MesResponse> SendRequestAsync(string operation, string jsonData);
        
        /// <summary>
        /// 设备过站验证
        /// </summary>
        /// <param name="testData">测试数据</param>
        /// <returns>验证是否成功</returns>
        Task<bool> EquipmentStationVerifyAsync(dynamic testData);
        
        /// <summary>
        /// 测试结果上报
        /// </summary>
        /// <param name="testData">测试数据</param>
        /// <returns>上报是否成功</returns>
        Task<bool> ReportTestDataAsync(dynamic testData);
    }
}