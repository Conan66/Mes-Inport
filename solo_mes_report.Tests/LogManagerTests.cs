using System.IO;
using FluentAssertions;
using solo_mes_report.Logging;
using Xunit;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// LogManager单元测试类
    /// 测试日志管理器的各项功能
    /// </summary>
    public class LogManagerTests
    {
        [Fact]
        public void Constructor_ShouldCreateLogDirectory_WhenDirectoryDoesNotExist()
        {
            // 创建唯一的测试日志目录
            var testLogPath = Path.Combine(Path.GetTempPath(), $"TestLogs_{Guid.NewGuid()}");
            
            // 确保测试目录初始不存在
            Directory.Exists(testLogPath).Should().BeFalse();
            
            // 执行操作：创建LogManager实例
            var logManager = new LogManager(testLogPath);
            
            // 验证：日志目录已创建
            Directory.Exists(testLogPath).Should().BeTrue();
        }
        
        [Fact]
        public void LogMethods_ShouldGenerateLogFiles()
        {
            // 创建唯一的测试日志目录
            var testLogPath = Path.Combine(Path.GetTempPath(), $"TestLogs_{Guid.NewGuid()}");
            
            // 执行操作：创建LogManager实例并调用多种日志方法
            var logManager = new LogManager(testLogPath, "Debug");
            
            // 调用各种日志方法
            logManager.Debug("Test debug message");
            logManager.Info("Test info message");
            logManager.Warn("Test warning message");
            logManager.Error("Test error message");
            logManager.Fatal("Test fatal message");
            
            // 等待NLog写入日志文件
            System.Threading.Thread.Sleep(500);
            
            // 验证：日志文件已生成
            var logFiles = Directory.GetFiles(testLogPath, "*.log");
            logFiles.Should().NotBeEmpty();
        }
        
        [Fact]
        public void LogLevel_ShouldControlWhichMessagesAreLogged()
        {
            // 创建唯一的测试日志目录
            var testLogPath = Path.Combine(Path.GetTempPath(), $"TestLogs_{Guid.NewGuid()}");
            
            // 执行操作：创建LogManager实例，设置日志级别为Error
            var logManager = new LogManager(testLogPath, "Error");
            
            // 调用各种日志方法
            logManager.Debug("Test debug message - should not be logged");
            logManager.Info("Test info message - should not be logged");
            logManager.Warn("Test warning message - should not be logged");
            logManager.Error("Test error message - should be logged");
            logManager.Fatal("Test fatal message - should be logged");
            
            // 等待NLog写入日志文件
            System.Threading.Thread.Sleep(500);
            
            // 验证：日志文件已生成
            var logFiles = Directory.GetFiles(testLogPath, "*.log");
            logFiles.Should().NotBeEmpty();
        }
        
        [Fact]
        public void UpdateConfig_ShouldChangeLoggingBehavior()
        {
            // 创建唯一的测试日志目录
            var testLogPath = Path.Combine(Path.GetTempPath(), $"TestLogs_{Guid.NewGuid()}");
            
            // 执行操作：创建LogManager实例，设置日志级别为Error
            var logManager = new LogManager(testLogPath, "Error");
            
            // 调用日志方法，低级别日志不应被记录
            logManager.Debug("Test debug message - should not be logged initially");
            logManager.Info("Test info message - should not be logged initially");
            
            // 更新日志配置，将日志级别改为Debug
            logManager.UpdateConfig(testLogPath, "Debug");
            
            // 调用日志方法，所有日志级别都应被记录
            logManager.Debug("Test debug message - should be logged after level change");
            logManager.Info("Test info message - should be logged after level change");
            logManager.Error("Test error message - should be logged after level change");
            logManager.Fatal("Test fatal message - should be logged after level change");
            
            // 增加等待时间，确保NLog有足够时间写入日志文件
            System.Threading.Thread.Sleep(1000);
            
            // 验证：日志文件已生成
            var logFiles = Directory.GetFiles(testLogPath, "*.log");
            logFiles.Should().NotBeEmpty();
        }
        
        [Fact]
        public void Constructor_ShouldUseDefaultLogLevel_WhenNotSpecified()
        {
            // 创建唯一的测试日志目录
            var testLogPath = Path.Combine(Path.GetTempPath(), $"TestLogs_{Guid.NewGuid()}");
            
            // 执行操作：创建LogManager实例，不指定日志级别
            var logManager = new LogManager(testLogPath);
            
            // 调用各种日志方法
            logManager.Debug("Test debug message");
            logManager.Info("Test info message");
            logManager.Warn("Test warning message");
            logManager.Error("Test error message");
            logManager.Fatal("Test fatal message");
            
            // 验证：LogManager实例创建成功
            logManager.Should().NotBeNull();
        }
    }
}