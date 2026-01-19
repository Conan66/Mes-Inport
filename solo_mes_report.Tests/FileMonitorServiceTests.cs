using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using solo_mes_report.Config;
using solo_mes_report.DataParser;
using solo_mes_report.FileMonitor;
using solo_mes_report.Logging;
using solo_mes_report.MesCommunication;
using Xunit;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// FileMonitorService单元测试类
    /// 使用Moq模拟依赖，测试文件监控器的各种场景
    /// </summary>
    public class FileMonitorServiceTests : TestBase
    {
        private readonly Mock<IMesClient> _mockMesClient;
        private readonly string _testFile = "test_file.7z";
        
        public FileMonitorServiceTests() : base()
        {
            // 初始化所有依赖项
            InitializeAll();
            
            _mockMesClient = new Mock<IMesClient>();
            
            // 设置配置属性
            _configManager.DeleteProcessedFiles = false;
            _configManager.TempExtractPath = Path.GetTempPath();
            _configManager.MonitorPath = Path.GetTempPath();
            _configManager.MaxConcurrentTasks = 5;
            
            _mockMesClient.Setup(m => m.IsConnected).Returns(true);
            
            // 创建测试数据
            var testData = new DataParserService.TestData
            {
                EquipmentId = "TestEqp",
                ProductModel = "BG02 B03后盖",
                TestItem = "气密性测试",
                TestResult = "PASS",
                TestValue = 123.45,
                TestUnit = "Pa",
                TestTime = DateTime.Now,
                OriginalFilePath = _testFile
            };
            
            // 设置MES客户端的行为 - 使用具体类型而不是dynamic
            _mockMesClient.Setup(m => m.EquipmentStationVerifyAsync(It.IsAny<DataParserService.TestData>()))
                .ReturnsAsync(true);
            _mockMesClient.Setup(m => m.ReportTestDataAsync(It.IsAny<DataParserService.TestData>()))
                .ReturnsAsync(true);
        }
        
        [Fact]
        public void Constructor_ShouldInitializeCorrectly_WithValidDependencies()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 验证：实例创建成功
            fileMonitorService.Should().NotBeNull();
        }
        
        [Fact]
        public void StartMonitoring_ShouldInitializeWatcher_WhenCalled()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 执行操作：启动监控
            fileMonitorService.StartMonitoring();
            
            // 验证：监控器已启动，没有抛出异常
            // 由于Watcher是私有的，我们无法直接访问，但可以通过调用StopMonitoring来验证
            fileMonitorService.StopMonitoring();
        }
        
        [Fact]
        public void StopMonitoring_ShouldStopWatcher_WhenCalled()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 先启动监控
            fileMonitorService.StartMonitoring();
            
            // 执行操作：停止监控
            fileMonitorService.StopMonitoring();
            
            // 验证：监控器已停止，没有抛出异常
            // 我们可以再次调用StartMonitoring来验证监控器可以重新启动
            fileMonitorService.StartMonitoring();
            fileMonitorService.StopMonitoring();
        }
        
        [Fact]
        public void AddFileToQueue_ShouldAddFile_WhenValid7zFile()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 创建一个临时的7z文件用于测试
            string tempFile = Path.Combine(Path.GetTempPath(), "test_file.7z");
            File.Create(tempFile).Dispose();
            
            try
            {
                // 执行操作：添加文件到队列
                fileMonitorService.AddFileToQueue(tempFile);
                
                // 验证：队列计数应该增加
                fileMonitorService.QueueCount.Should().BeGreaterThan(0);
            }
            finally
            {
                // 清理临时文件
                File.Delete(tempFile);
            }
        }
        
        [Fact]
        public void AddFileToQueue_ShouldNotAddFile_WhenInvalidFileType()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 创建一个临时的txt文件用于测试
            string tempFile = Path.Combine(Path.GetTempPath(), "test_file.txt");
            File.Create(tempFile).Dispose();
            
            try
            {
                // 执行操作：添加无效文件类型到队列
                fileMonitorService.AddFileToQueue(tempFile);
                
                // 验证：队列计数应该为0
                fileMonitorService.QueueCount.Should().Be(0);
            }
            finally
            {
                // 清理临时文件
                File.Delete(tempFile);
            }
        }
        
        [Fact]
        public void UpdateConfig_ShouldUpdateConfiguration_WhenCalled()
        {
            // 创建初始FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 创建新的配置管理器实例
            string newTempConfigFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".ini");
            var newConfig = new ConfigManager(newTempConfigFile);
            newConfig.DeleteProcessedFiles = true;
            newConfig.TempExtractPath = Path.GetTempPath();
            newConfig.MonitorPath = Path.GetTempPath();
            newConfig.MaxConcurrentTasks = 10;
            
            // 执行操作：更新配置
            fileMonitorService.UpdateConfig(newConfig);
            
            // 验证：配置已更新，没有抛出异常
            // 我们可以通过重新启动监控器来验证
            fileMonitorService.StartMonitoring();
            fileMonitorService.StopMonitoring();
        }
        
        [Fact]
        public void QueueCount_ShouldReturnCurrentQueueSize()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 创建多个临时的7z文件用于测试
            List<string> tempFiles = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                string tempFile = Path.Combine(Path.GetTempPath(), $"test_file_{i}.7z");
                File.Create(tempFile).Dispose();
                tempFiles.Add(tempFile);
            }
            
            try
            {
                // 初始验证：队列为空
                fileMonitorService.QueueCount.Should().Be(0);
                
                // 执行操作：添加多个文件到队列
                foreach (var tempFile in tempFiles)
                {
                    fileMonitorService.AddFileToQueue(tempFile);
                }
                
                // 验证：队列计数应该等于添加的文件数
                fileMonitorService.QueueCount.Should().Be(tempFiles.Count);
            }
            finally
            {
                // 清理临时文件
                foreach (var tempFile in tempFiles)
                {
                    File.Delete(tempFile);
                }
            }
        }
        
        [Fact]
        public void CurrentProcessingCount_ShouldReturnZero_WhenNoFilesProcessing()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 验证：当前处理计数应该为0
            fileMonitorService.CurrentProcessingCount.Should().Be(0);
        }
        
        [Fact]
        public void StartStopSequence_ShouldWorkCorrectly()
        {
            // 创建FileMonitorService实例
            var fileMonitorService = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mockMesClient.Object);
            
            // 执行操作：多次启动和停止监控
            for (int i = 0; i < 3; i++)
            {
                fileMonitorService.StartMonitoring();
                fileMonitorService.StopMonitoring();
            }
            
            // 验证：没有抛出异常，说明启动停止序列工作正常
        }
    }
}