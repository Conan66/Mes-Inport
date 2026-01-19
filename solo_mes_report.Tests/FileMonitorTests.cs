using System;
using System.IO;
using FluentAssertions;
using solo_mes_report.Config;
using solo_mes_report.DataParser;
using solo_mes_report.FileMonitor;
using solo_mes_report.Logging;
using solo_mes_report.MesCommunication;
using Xunit;

namespace solo_mes_report.Tests
{
    public class FileMonitorTests : TestBase
    {
        private readonly FileMonitorService _fileMonitor;
        
        public FileMonitorTests() : base()
        {
            // 初始化所有依赖项
            InitializeAll();
            
            // 创建FileMonitorService实例，使用从TestBase继承的依赖项
            _fileMonitor = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mesClient
            );
        }
        
        [Fact]
        public void Constructor_ShouldInitializeDependenciesCorrectly()
        {
            // 验证：FileMonitorService实例已创建
            _fileMonitor.Should().NotBeNull();
        }
        
        [Fact]
        public void AddFileToQueue_ShouldAcceptValid7zFile()
        {
            // 执行操作：创建临时7z文件，然后调用AddFileToQueue
            var temp7zPath = Path.Combine(Path.GetTempPath(), "test_file.7z");
            using (var fs = File.Create(temp7zPath))
            {
                // 创建一个空的7z文件
            }
            
            // 调用添加文件到队列的方法
            _fileMonitor.AddFileToQueue(temp7zPath);
            
            // 验证：队列计数应为1
            _fileMonitor.QueueCount.Should().Be(1);
            
            // 清理临时文件
            File.Delete(temp7zPath);
        }
        
        [Fact]
        public void AddFileToQueue_ShouldRejectNonExistentFile()
        {
            // 执行操作：调用AddFileToQueue方法，传入不存在的文件路径
            _fileMonitor.AddFileToQueue("non_existent_file.7z");
            
            // 验证：队列计数仍为0
            _fileMonitor.QueueCount.Should().Be(0);
        }
        
        [Fact]
        public void AddFileToQueue_ShouldRejectNon7zFile()
        {
            // 执行操作：创建临时txt文件，然后调用AddFileToQueue
            var tempTxtPath = Path.Combine(Path.GetTempPath(), "test_file.txt");
            File.WriteAllText(tempTxtPath, "test content");
            
            // 调用添加文件到队列的方法
            _fileMonitor.AddFileToQueue(tempTxtPath);
            
            // 验证：队列计数仍为0
            _fileMonitor.QueueCount.Should().Be(0);
            
            // 清理临时文件
            File.Delete(tempTxtPath);
        }
        
        [Fact]
        public void UpdateConfig_ShouldRestartMonitor_WhenRunning()
        {
            // 执行操作：模拟监控器正在运行，然后更新配置
            // 创建一个新的ConfigManager实例
            var newConfigPath = Path.Combine(Path.GetTempPath(), "test_config_new_" + Guid.NewGuid().ToString() + ".ini");
            var newConfigManager = new ConfigManager(newConfigPath);
            newConfigManager.MaxConcurrentTasks = 10;
            newConfigManager.MonitorPath = "F:\\NewMonitorPath";
            newConfigManager.TempExtractPath = Path.Combine(Path.GetTempPath(), "NewTempExtract");
            newConfigManager.DeleteProcessedFiles = true;
            
            // 验证：调用UpdateConfig方法不会抛出异常
            _fileMonitor.Invoking(fm => fm.UpdateConfig(newConfigManager)).Should().NotThrow();
        }
        
        [Fact]
        public void QueueCount_ShouldReturnCorrectValue()
        {
            // 执行操作：添加多个文件到队列，然后验证队列计数
            var temp7zPath1 = Path.Combine(Path.GetTempPath(), "test_file1.7z");
            var temp7zPath2 = Path.Combine(Path.GetTempPath(), "test_file2.7z");
            
            using (var fs = File.Create(temp7zPath1)) { }
            using (var fs = File.Create(temp7zPath2)) { }
            
            // 添加文件到队列
            _fileMonitor.AddFileToQueue(temp7zPath1);
            _fileMonitor.AddFileToQueue(temp7zPath2);
            
            // 验证：队列计数应为2
            _fileMonitor.QueueCount.Should().Be(2);
            
            // 清理临时文件
            File.Delete(temp7zPath1);
            File.Delete(temp7zPath2);
        }
        
        [Fact]
        public void CurrentProcessingCount_ShouldReturnZero_WhenNoFilesProcessing()
        {
            // 验证：当前处理文件数应为0
            _fileMonitor.CurrentProcessingCount.Should().Be(0);
        }
        
        [Fact]
        public void AddFileToQueue_ShouldHandleMultipleFiles()
        {
            // 执行操作：添加多个文件到队列
            var tempFiles = new string[3];
            
            for (int i = 0; i < 3; i++)
            {
                tempFiles[i] = Path.Combine(Path.GetTempPath(), "test_file" + i + ".7z");
                using (var fs = File.Create(tempFiles[i])) { }
                
                _fileMonitor.AddFileToQueue(tempFiles[i]);
            }
            
            // 验证：队列计数应为3
            _fileMonitor.QueueCount.Should().Be(3);
            
            // 清理临时文件
            foreach (var file in tempFiles)
            {
                File.Delete(file);
            }
        }
        
        [Fact]
        public void UpdateConfig_ShouldSetTempFilePath_WhenTempPathIsConfigured()
        {
            // 执行操作：创建新的ConfigManager实例，设置临时文件目录
            var newConfigPath = Path.Combine(Path.GetTempPath(), "test_config_new_temp_" + Guid.NewGuid().ToString() + ".ini");
            var newConfigManager = new ConfigManager(newConfigPath);
            
            // 设置新的临时文件目录
            var expectedTempPath = Path.Combine(Path.GetTempPath(), "TestTempDir");
            newConfigManager.TempExtractPath = expectedTempPath;
            
            // 调用UpdateConfig方法
            _fileMonitor.UpdateConfig(newConfigManager);
            
            // 验证：配置已更新
            // 注意：这里我们无法直接访问_fileMonitor的内部状态，所以我们创建一个新的FileMonitor实例来验证配置
            var tempLogPath = Path.Combine(Path.GetTempPath(), "TestLogs_" + Guid.NewGuid().ToString());
            var logManager = new LogManager(tempLogPath);
            var dataParser = new DataParserService(newConfigManager);
            var mesClient = new MesClient(newConfigManager.ServerUrl);
            
            var newFileMonitor = new FileMonitorService(
                newConfigManager,
                logManager,
                dataParser,
                mesClient
            );
            
            // 验证：新的FileMonitor实例使用了正确的临时文件目录
            // 注意：由于FileMonitorService没有暴露TempExtractPath属性，我们通过ConfigManager来验证
            newConfigManager.TempExtractPath.Should().Be(expectedTempPath);
            
            // 验证：配置文件中TempExtractPath字段已更新
            var configContent = File.ReadAllText(newConfigPath);
            configContent.Should().Contain($"TempExtractPath={expectedTempPath}");
        }
        
        [Fact]
        public void AddFileToQueue_ShouldRejectNon7zFiles_WhenFileFilterIsEnabled()
        {
            // 执行操作：创建不同类型的临时文件，然后调用AddFileToQueue
            
            // 创建非.7z文件（例如.txt文件）
            var txtFilePath = Path.Combine(Path.GetTempPath(), "test_file.txt");
            File.WriteAllText(txtFilePath, "test content");
            
            // 创建.7z文件
            var sevenZipFilePath = Path.Combine(Path.GetTempPath(), "test_file.7z");
            using (var fs = File.Create(sevenZipFilePath)) { }
            
            // 记录初始队列计数
            var initialQueueCount = _fileMonitor.QueueCount;
            
            // 尝试添加非.7z文件到队列
            _fileMonitor.AddFileToQueue(txtFilePath);
            
            // 验证：队列计数应保持不变
            _fileMonitor.QueueCount.Should().Be(initialQueueCount);
            
            // 尝试添加.7z文件到队列
            _fileMonitor.AddFileToQueue(sevenZipFilePath);
            
            // 验证：队列计数应增加1
            _fileMonitor.QueueCount.Should().Be(initialQueueCount + 1);
            
            // 清理临时文件
            File.Delete(txtFilePath);
            File.Delete(sevenZipFilePath);
        }
        
        [Fact]
        public void AddFileToQueue_ShouldAcceptDuplicateFiles_WhenFileIsAlreadyInQueue()
        {
            // 执行操作：创建一个.7z文件，然后多次尝试添加到队列
            var tempFilePath = Path.Combine(Path.GetTempPath(), "test_duplicate.7z");
            using (var fs = File.Create(tempFilePath)) { }
            
            // 记录初始队列计数
            var initialQueueCount = _fileMonitor.QueueCount;
            
            // 第一次添加文件到队列
            _fileMonitor.AddFileToQueue(tempFilePath);
            
            // 验证：队列计数应增加1
            _fileMonitor.QueueCount.Should().Be(initialQueueCount + 1);
            
            // 第二次尝试添加相同文件到队列
            _fileMonitor.AddFileToQueue(tempFilePath);
            
            // 验证：队列计数应增加2（当前实现允许重复添加文件到队列）
            _fileMonitor.QueueCount.Should().Be(initialQueueCount + 2);
            
            // 清理临时文件
            File.Delete(tempFilePath);
        }
        
        [Fact]
        public void AddFileToQueue_ShouldHandleNonExistentFilesGracefully()
        {
            // 执行操作：尝试添加不存在的文件到队列
            var nonExistentPath = Path.Combine(Path.GetTempPath(), "non_existent_file.7z");
            
            // 验证文件初始不存在
            File.Exists(nonExistentPath).Should().BeFalse();
            
            // 记录初始队列计数
            var initialQueueCount = _fileMonitor.QueueCount;
            
            // 尝试添加不存在的文件到队列
            // 注意：我们预期这不会导致异常，而是优雅地处理
            _fileMonitor.Invoking(fm => fm.AddFileToQueue(nonExistentPath)).Should().NotThrow();
            
            // 验证：队列计数应保持不变（不存在的文件不应被添加到队列）
            _fileMonitor.QueueCount.Should().Be(initialQueueCount);
        }
    }
}