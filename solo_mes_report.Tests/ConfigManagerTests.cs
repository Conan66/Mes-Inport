using System.IO;
using FluentAssertions;
using solo_mes_report.Config;
using Xunit;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// ConfigManager单元测试类
    /// 测试配置管理器的各项功能
    /// </summary>
    public class ConfigManagerTests
    {
        private readonly string _testConfigPath;
        
        public ConfigManagerTests()
        {
            // 创建临时测试配置文件路径
            _testConfigPath = Path.Combine(Path.GetTempPath(), "test_config.ini");
            
            // 确保测试开始前临时文件不存在
            if (File.Exists(_testConfigPath))
            {
                File.Delete(_testConfigPath);
            }
        }
        
        [Fact]
        public void Constructor_ShouldCreateDefaultConfig_WhenFileDoesNotExist()
        {
            // 验证测试文件初始不存在
            File.Exists(_testConfigPath).Should().BeFalse();
            
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：配置文件已创建
            File.Exists(_testConfigPath).Should().BeTrue();
            
            // 验证：配置文件包含默认内容
            var content = File.ReadAllText(_testConfigPath);
            content.Should().Contain("[FileMonitor]");
            content.Should().Contain("[MESServer]");
            content.Should().Contain("[Logging]");
        }
        
        [Fact]
        public void MonitorPath_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认监控路径
            configManager.MonitorPath.Should().Be("F:\\Data\\TestResults");
        }
        
        [Fact]
        public void MonitorPath_ShouldReturnSetValue_WhenSet()
        {
            // 执行操作：创建ConfigManager实例并设置监控路径
            var configManager = new ConfigManager(_testConfigPath);
            var expectedPath = "F:\\Test\\NewPath";
            configManager.MonitorPath = expectedPath;
            
            // 重新创建实例以验证持久化
            var newConfigManager = new ConfigManager(_testConfigPath);
            
            // 验证：设置的值被正确保存和读取
            newConfigManager.MonitorPath.Should().Be(expectedPath);
        }
        
        [Fact]
        public void LogPath_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认日志路径
            configManager.LogPath.Should().Be("F:\\Logs");
        }
        
        [Fact]
        public void LogLevel_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认日志级别
            configManager.LogLevel.Should().Be("Info");
        }
        
        [Fact]
        public void UseProductionWSDL_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认不使用生产环境WSDL
            configManager.UseProductionWSDL.Should().BeFalse();
        }
        
        [Fact]
        public void UseProductionWSDL_ShouldReturnSetValue_WhenSet()
        {
            // 执行操作：创建ConfigManager实例并设置使用生产环境WSDL
            var configManager = new ConfigManager(_testConfigPath);
            configManager.UseProductionWSDL = true;
            
            // 重新创建实例以验证持久化
            var newConfigManager = new ConfigManager(_testConfigPath);
            
            // 验证：设置的值被正确保存和读取
            newConfigManager.UseProductionWSDL.Should().BeTrue();
        }
        
        [Fact]
        public void DeleteProcessedFiles_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认不删除已处理文件
            configManager.DeleteProcessedFiles.Should().BeFalse();
        }
        
        [Fact]
        public void Save_ShouldNotThrowException()
        {
            // 执行操作：创建ConfigManager实例并调用Save方法
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：Save方法不抛出异常
            configManager.Invoking(c => c.Save()).Should().NotThrow();
        }
        
        [Fact]
        public void Save_ShouldCreateBackupFile_WhenCalled()
        {
            // 执行操作：创建ConfigManager实例，修改配置，然后调用Save方法
            var configManager = new ConfigManager(_testConfigPath);
            configManager.MonitorPath = "F:\\NewTestPath";
            
            // 保存配置，这应该创建备份文件
            configManager.Save();
            
            // 验证：备份文件已创建
            var configDir = Path.GetDirectoryName(_testConfigPath)!;
            var backupFiles = Directory.GetFiles(configDir, $"{Path.GetFileName(_testConfigPath)}.bak.*");
            backupFiles.Should().NotBeEmpty();
        }
        
        [Fact]
        public void TempExtractPath_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认临时提取路径
            configManager.TempExtractPath.Should().Be("F:\\Data\\Temp");
        }
        
        [Fact]
        public void TempExtractPath_ShouldReturnSetValue_WhenSet()
        {
            // 执行操作：创建ConfigManager实例并设置临时提取路径
            var configManager = new ConfigManager(_testConfigPath);
            var expectedPath = "F:\\Test\\NewTempPath";
            configManager.TempExtractPath = expectedPath;
            
            // 重新创建实例以验证持久化
            var newConfigManager = new ConfigManager(_testConfigPath);
            
            // 验证：设置的值被正确保存和读取
            newConfigManager.TempExtractPath.Should().Be(expectedPath);
        }
        
        [Fact]
        public void LogRetentionDays_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认日志保留天数
            configManager.LogRetentionDays.Should().Be(30);
        }
        
        [Fact]
        public void LogRetentionDays_ShouldReturnSetValue_WhenSet()
        {
            // 执行操作：创建ConfigManager实例并设置日志保留天数
            var configManager = new ConfigManager(_testConfigPath);
            var expectedDays = 15;
            configManager.LogRetentionDays = expectedDays;
            
            // 重新创建实例以验证持久化
            var newConfigManager = new ConfigManager(_testConfigPath);
            
            // 验证：设置的值被正确保存和读取
            newConfigManager.LogRetentionDays.Should().Be(expectedDays);
        }
        
        [Fact]
        public void CheckInterval_ShouldReturnDefaultValue_WhenNotSet()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 验证：默认检查间隔
            configManager.CheckInterval.Should().Be(5000);
        }
        
        [Fact]
        public void CheckInterval_ShouldReturnSetValue_WhenSet()
        {
            // 执行操作：创建ConfigManager实例并设置检查间隔
            var configManager = new ConfigManager(_testConfigPath);
            var expectedInterval = 10000;
            configManager.CheckInterval = expectedInterval;
            
            // 重新创建实例以验证持久化
            var newConfigManager = new ConfigManager(_testConfigPath);
            
            // 验证：设置的值被正确保存和读取
            newConfigManager.CheckInterval.Should().Be(expectedInterval);
        }
        
        [Fact]
        public void Save_ShouldCreateBackupFile()
        {
            // 执行操作：创建ConfigManager实例，修改配置，然后保存
            var configManager = new ConfigManager(_testConfigPath);
            
            // 修改配置
            configManager.MonitorPath = "F:\\Test\\NewPath";
            
            // 保存配置，触发备份
            configManager.Save();
            
            // 验证：配置文件存在
            File.Exists(_testConfigPath).Should().BeTrue();
            
            // 验证：备份文件存在
            var configDir = Path.GetDirectoryName(_testConfigPath)!;
            var backupFiles = Directory.GetFiles(configDir, 
                $"{Path.GetFileName(_testConfigPath)}.bak.*");
            backupFiles.Should().NotBeEmpty();
        }
        
        [Fact]
        public void GetConfigValues_ShouldReturnCorrectValues()
        {
            // 执行操作：创建ConfigManager实例并读取配置值
            var configManager = new ConfigManager(_testConfigPath);
            
            // 设置一些配置值
            configManager.MonitorPath = "F:\\TestMonitor";
            configManager.TempExtractPath = "F:\\TempExtract";
            configManager.TestWSDLPath = "F:\\Test.wsdl";
            configManager.ProductionWSDLPath = "F:\\Production.wsdl";
            configManager.UseProductionWSDL = false;
            
            // 保存配置
            configManager.Save();
            
            // 重新创建实例以验证配置持久化
            var newConfigManager = new ConfigManager(_testConfigPath);
            
            // 验证：配置值被正确保存和读取
            newConfigManager.MonitorPath.Should().Be("F:\\TestMonitor");
            newConfigManager.TempExtractPath.Should().Be("F:\\TempExtract");
            newConfigManager.TestWSDLPath.Should().Be("F:\\Test.wsdl");
            newConfigManager.ProductionWSDLPath.Should().Be("F:\\Production.wsdl");
            newConfigManager.UseProductionWSDL.Should().BeFalse();
        }
        
        [Fact]
        public void ConfigFile_ShouldContainRequiredSections()
        {
            // 执行操作：创建ConfigManager实例
            var configManager = new ConfigManager(_testConfigPath);
            
            // 保存配置，确保文件内容完整
            configManager.Save();
            
            // 验证：配置文件存在
            File.Exists(_testConfigPath).Should().BeTrue();
            
            // 读取配置文件内容
            var content = File.ReadAllText(_testConfigPath);
            
            // 验证：配置文件包含必要的配置节
            content.Should().Contain("[FileMonitor]");
            content.Should().Contain("[MESServer]");
            content.Should().Contain("[Logging]");
            content.Should().Contain("[WSDL]");
            
            // 验证：配置文件包含必要的WSDL配置项
            content.Should().Contain("TestWSDLPath");
            content.Should().Contain("ProductionWSDLPath");
            content.Should().Contain("UseProduction");
        }
    }
}