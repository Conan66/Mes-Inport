using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using solo_mes_report.Config;
using solo_mes_report.DataParser;
using solo_mes_report.Logging;
using solo_mes_report.MesCommunication;

namespace solo_mes_report.FileMonitor
{
    /// <summary>
    /// 文件监控器类，用于监控指定目录下的.7z文件并进行处理
    /// </summary>
    public class FileMonitorService
    {
        // 文件系统监控器
        private FileSystemWatcher? _watcher;
        // 配置管理器
        private ConfigManager _configManager;
        // 日志管理器
        private readonly LogManager _logManager;
        // 数据解析器
        private readonly DataParserService _dataParser;
        // MES客户端
        private readonly IMesClient _mesClient;
        // 文件处理队列
        private readonly ConcurrentQueue<string> _fileQueue;
        // 信号量，用于控制并发处理数量
        private SemaphoreSlim _semaphore;
        // 是否正在运行
        private bool _isRunning;
        // 临时提取目录
        private string _tempExtractPath;
        
        /// <summary>
        /// 构造函数，初始化文件监控器
        /// </summary>
        /// <param name="configManager">配置管理器实例</param>
        /// <param name="logManager">日志管理器实例</param>
        /// <param name="dataParser">数据解析器实例</param>
        /// <param name="mesClient">MES客户端实例</param>
        public FileMonitorService(ConfigManager configManager, LogManager logManager, DataParserService dataParser, IMesClient mesClient)
        {
            _configManager = configManager;
            _logManager = logManager;
            _dataParser = dataParser;
            _mesClient = mesClient;
            
            // 初始化文件队列
            _fileQueue = new ConcurrentQueue<string>();
            
            // 初始化信号量，控制并发处理数量
            _semaphore = new SemaphoreSlim(_configManager.MaxConcurrentTasks);
            
            // 获取临时提取目录
            _tempExtractPath = _configManager.TempExtractPath;
            
            // 确保临时目录存在
            Directory.CreateDirectory(_tempExtractPath);
        }
        
        /// <summary>
        /// 启动文件监控
        /// </summary>
        public void StartMonitoring()
        {
            if (_isRunning)
            {
                return;
            }
            
            // 初始化文件系统监控器
            _watcher = new FileSystemWatcher
            {
                Path = _configManager.MonitorPath,
                Filter = "*.7z", // 只监控.7z文件
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
                IncludeSubdirectories = false // 不监控子目录
            };
            
            // 注册事件处理程序
            _watcher.Created += OnFileCreated;
            _watcher.Error += OnWatcherError;
            
            // 启动监控
            _watcher.EnableRaisingEvents = true;
            _isRunning = true;
            
            // 启动文件处理任务
            Task.Run(() => ProcessFileQueue());
            
            _logManager.Overview($"文件监控已启动，监控目录: {_configManager.MonitorPath}");
        }
        
        /// <summary>
        /// 停止文件监控
        /// </summary>
        public void StopMonitoring()
        {
            if (!_isRunning)
            {
                return;
            }
            
            // 停止监控
            _watcher!.EnableRaisingEvents = false;
            _watcher.Dispose();
            _isRunning = false;
            
            _logManager.Overview($"文件监控已停止");
        }
        
        /// <summary>
        /// 文件创建事件处理程序
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                // 等待文件完全写入
                //Thread.Sleep(1000);
                
                // 检查文件是否存在且可访问
                if (File.Exists(e.FullPath))
                {
                    // 将文件加入处理队列
                    _fileQueue.Enqueue(e.FullPath);
                    _logManager.Detail($"新文件已加入队列: {e.FullPath}");
                }
            }
            catch (Exception ex)
            {
                _logManager.Error($"处理新文件时发生错误: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// 监控器错误事件处理程序
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void OnWatcherError(object sender, ErrorEventArgs e)
        {
            _logManager.Error($"文件监控器发生错误: {e.GetException().Message}", e.GetException());
        }
        
        /// <summary>
        /// 处理文件队列中的文件
        /// </summary>
        private async Task ProcessFileQueue()
        {
            while (_isRunning)
            {
                // 尝试从队列中获取文件
                if (_fileQueue.TryDequeue(out string filePath))
                {
                    // 等待信号量
                    await _semaphore.WaitAsync();
                    
                    // 异步处理文件
                    _ = ProcessFileAsync(filePath);
                }
                else
                {
                    // 队列为空，等待一段时间后重试
                    await Task.Delay(1000);
                }
            }
        }
        
        /// <summary>
        /// 异步处理单个文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        private async Task ProcessFileAsync(string filePath)
        {
            List<string> extractedFiles = null;
            
            try
            {
                _logManager.Detail($"开始处理文件: {filePath}");
                
                // 1. 连接状态检查
                _logManager.Detail($"检查MES连接状态: {filePath}");
                if (!_mesClient.IsConnected)
                {
                    _logManager.Warn($"MES连接状态异常，尝试重新连接: {filePath}");
                    bool reconnected = await _mesClient.CheckConnectionAsync();
                    if (!reconnected)
                    {
                        _logManager.Error($"MES连接失败，终止文件处理: {filePath}");
                        return;
                    }
                    _logManager.Info($"MES连接已恢复: {filePath}");
                }
                
                // 2. 提取.7z文件
                _logManager.Detail($"开始提取文件: {filePath}");
                extractedFiles = _dataParser.Extract7zFile(filePath, _tempExtractPath);
                if (extractedFiles.Count == 0)
                {
                    _logManager.Error($"文件提取失败: {filePath}");
                    return;
                }
                _logManager.Detail($"文件提取成功，共提取 {extractedFiles.Count} 个文件: {filePath}");
                
                // 3. 解析测试数据
                _logManager.Detail($"开始解析测试数据: {filePath}");
                var testDataList = _dataParser.BatchParseTestData(extractedFiles, filePath);
                if (testDataList.Count == 0)
                {
                    _logManager.Error($"数据解析失败: {filePath}");
                    return;
                }
                _logManager.Detail($"数据解析成功，共解析 {testDataList.Count} 条测试数据: {filePath}");
                
                // 4. 遍历处理每条测试数据
                foreach (var testData in testDataList)
                {
                    _logManager.Detail($"开始处理单条测试数据: 设备ID={testData.EquipmentId}, 文件={filePath}");
                    
                    try
                    {
                        // 5. 测试结果验证
                        if (testData.TestResult != "PASS")
                        {
                            _logManager.Warn($"测试结果不是PASS，跳过处理: 设备ID={testData.EquipmentId}, 测试结果={testData.TestResult}, 文件={filePath}");
                            continue;
                        }
                        
                        // 6. 设备过站验证
                        _logManager.Detail($"开始设备过站验证: 设备ID={testData.EquipmentId}, 文件={filePath}");
                        bool stationVerified = await _mesClient.EquipmentStationVerifyAsync(testData);
                        if (!stationVerified)
                        {
                            _logManager.Error($"设备过站验证失败: 设备ID={testData.EquipmentId}, 文件={filePath}");
                            continue;
                        }
                        _logManager.Info($"设备过站验证成功: 设备ID={testData.EquipmentId}, 文件={filePath}");
                        
                        // 7. 测试数据上报
                        _logManager.Detail($"开始测试数据上报: 设备ID={testData.EquipmentId}, 文件={filePath}");
                        bool success = await _mesClient.ReportTestDataAsync(testData);
                        if (success)
                        {
                            _logManager.Info($"测试数据上报成功: 设备ID={testData.EquipmentId}, 测试结果={testData.TestResult}, 文件={filePath}");
                        }
                        else
                        {
                            _logManager.Error($"测试数据上报失败: 设备ID={testData.EquipmentId}, 文件={filePath}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logManager.Error($"处理单条测试数据时发生异常: 设备ID={testData.EquipmentId}, 文件={filePath}", ex);
                    }
                }
                
                // 7. 根据配置决定是否删除已处理文件
                if (_configManager.DeleteProcessedFiles)
                {
                    File.Delete(filePath);
                    _logManager.Detail($"已删除已处理文件: {filePath}");
                }
                
                _logManager.Info($"文件处理完成: {filePath}");
            }
            catch (Exception ex)
            {
                _logManager.Error($"处理文件时发生异常: {filePath}", ex);
            }
            finally
            {
                // 清理临时文件
                if (extractedFiles != null && extractedFiles.Count > 0)
                {
                    _logManager.Detail($"清理临时文件: {filePath}");
                    _dataParser.CleanupTempFiles(extractedFiles);
                }
                
                // 释放信号量
                _semaphore.Release();
            }
        }
        
        /// <summary>
        /// 手动添加文件到处理队列
        /// </summary>
        /// <param name="filePath">文件路径</param>
        public void AddFileToQueue(string filePath)
        {
            if (File.Exists(filePath) && Path.GetExtension(filePath).Equals(".7z", StringComparison.OrdinalIgnoreCase))
            {
                _fileQueue.Enqueue(filePath);
                _logManager.Detail($"手动添加文件到队列: {filePath}");
            }
            else
            {
                _logManager.Error($"无效的文件路径或文件类型: {filePath}");
            }
        }
        
        /// <summary>
        /// 获取当前队列中的文件数量
        /// </summary>
        public int QueueCount => _fileQueue.Count;
        
        /// <summary>
        /// 获取当前正在处理的文件数量
        /// </summary>
        public int CurrentProcessingCount => _configManager.MaxConcurrentTasks - _semaphore.CurrentCount;
        
        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="configManager">新的配置管理器实例</param>
        public void UpdateConfig(ConfigManager configManager)
        {
            // 保存新的配置管理器
            var oldIsRunning = _isRunning;
            var oldMonitorPath = _configManager.MonitorPath;
            
            // 停止监控器
            if (oldIsRunning)
            {
                StopMonitoring();
            }
            
            // 更新配置管理器引用
            _configManager = configManager;
            
            // 更新信号量（如果最大并发数有变化）
            if (_semaphore.CurrentCount != configManager.MaxConcurrentTasks)
            {
                _semaphore.Dispose();
                _semaphore = new SemaphoreSlim(configManager.MaxConcurrentTasks);
            }
            
            // 更新临时提取目录
            _tempExtractPath = configManager.TempExtractPath;
            
            // 确保临时目录存在
            Directory.CreateDirectory(_tempExtractPath);
            
            // 重新启动监控器（如果之前在运行）
            if (oldIsRunning)
            {
                StartMonitoring();
            }
        }
    }
}
