using System;
using System.IO;
using solo_mes_report.Config;
using solo_mes_report.DataParser;
using solo_mes_report.FileMonitor;
using solo_mes_report.Logging;
using solo_mes_report.MesCommunication;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// 统一测试基类，提供通用的测试初始化和清理逻辑
    /// </summary>
    public class TestBase : IDisposable
    {
        protected ConfigManager _configManager;
        protected LogManager _logManager;
        protected DataParserService _dataParser;
        protected MesClient _mesClient;
        protected FileMonitorService _fileMonitorService;
        
        // 测试资源路径
        protected readonly string _testFilesPath = "f:\\AICodeFiles\\solo_mes_report\\Files";
        protected readonly string _testZipFilePath = "f:\\AICodeFiles\\solo_mes_report\\Files\\99090DBEG251111KA20101333_094143_Equipment.7z";
        
        // 临时文件和目录
        protected readonly string _tempConfigPath;
        protected readonly string _tempLogPath;
        protected readonly string _tempExtractPath;
        
        public TestBase()
        {
            // 生成唯一的临时文件路径，避免并行测试冲突
            var guid = Guid.NewGuid().ToString();
            _tempConfigPath = Path.Combine(Path.GetTempPath(), $"test_config_{guid}.ini");
            _tempLogPath = Path.Combine(Path.GetTempPath(), $"TestLogs_{guid}");
            _tempExtractPath = Path.Combine(Path.GetTempPath(), $"TempExtract_{guid}");
        }
        
        /// <summary>
        /// 初始化配置管理器
        /// </summary>
        protected virtual void InitializeConfigManager()
        {
            // 初始化配置管理器
            _configManager = new ConfigManager(_tempConfigPath);
            
            // 设置默认配置值
            _configManager.MaxConcurrentTasks = 5;
            _configManager.MonitorPath = "F:\\TestMonitor";
            _configManager.TempExtractPath = _tempExtractPath;
            _configManager.DeleteProcessedFiles = false;
            _configManager.ServerUrl = "http://test.mes-server.com/service";
            _configManager.ProductModel = "BG02 B03后盖";
            _configManager.TestItem = "气密性测试";
        }
        
        /// <summary>
        /// 初始化日志管理器
        /// </summary>
        protected virtual void InitializeLogManager()
        {
            // 初始化日志管理器
            _logManager = new LogManager(_tempLogPath);
        }
        
        /// <summary>
        /// 初始化数据解析器
        /// </summary>
        protected virtual void InitializeDataParser()
        {
            // 确保配置管理器已初始化
            if (_configManager == null)
            {
                InitializeConfigManager();
            }
            
            // 初始化数据解析器
            _dataParser = new DataParserService(_configManager);
        }
        
        /// <summary>
        /// 初始化MES客户端
        /// </summary>
        protected virtual void InitializeMesClient()
        {
            // 确保配置管理器已初始化
            if (_configManager == null)
            {
                InitializeConfigManager();
            }
            
            // 初始化MES客户端
            _mesClient = new MesClient(_configManager.ServerUrl);
        }
        
        /// <summary>
        /// 初始化文件监控服务
        /// </summary>
        protected virtual void InitializeFileMonitorService()
        {
            // 确保所有依赖项已初始化
            if (_configManager == null)
                InitializeConfigManager();
            if (_logManager == null)
                InitializeLogManager();
            if (_dataParser == null)
                InitializeDataParser();
            if (_mesClient == null)
                InitializeMesClient();
            
            // 初始化文件监控服务
            _fileMonitorService = new FileMonitorService(_configManager, _logManager, _dataParser, _mesClient);
        }
        
        /// <summary>
        /// 初始化所有依赖项
        /// </summary>
        protected virtual void InitializeAll()
        {
            InitializeConfigManager();
            InitializeLogManager();
            InitializeDataParser();
            InitializeMesClient();
            InitializeFileMonitorService();
        }
        
        /// <summary>
        /// 清理测试资源
        /// </summary>
        public virtual void Dispose()
        {
            // 清理临时文件和目录
            try
            {
                if (File.Exists(_tempConfigPath))
                {
                    File.Delete(_tempConfigPath);
                }
                
                if (Directory.Exists(_tempLogPath))
                {
                    Directory.Delete(_tempLogPath, true);
                }
                
                if (Directory.Exists(_tempExtractPath))
                {
                    Directory.Delete(_tempExtractPath, true);
                }
            }
            catch (IOException)
            {
                // 忽略文件占用错误，测试已经完成
            }
            catch (UnauthorizedAccessException)
            {
                // 忽略权限错误，测试已经完成
            }
        }
        
        /// <summary>
        /// 创建临时测试文件
        /// </summary>
        /// <param name="extension">文件扩展名</param>
        /// <param name="content">文件内容</param>
        /// <returns>临时文件路径</returns>
        protected string CreateTempFile(string extension, string content = "")
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}.{extension}");
            File.WriteAllText(tempPath, content);
            return tempPath;
        }
        
        /// <summary>
        /// 创建临时空7z文件
        /// </summary>
        /// <returns>临时7z文件路径</returns>
        protected string CreateTemp7zFile()
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}.7z");
            using (var fs = File.Create(tempPath))
            {
                // 创建空文件
            }
            return tempPath;
        }
        
        /// <summary>
        /// 创建临时目录
        /// </summary>
        /// <returns>临时目录路径</returns>
        protected string CreateTempDirectory()
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"TestDir_{Guid.NewGuid()}");
            Directory.CreateDirectory(tempPath);
            return tempPath;
        }
    }
}