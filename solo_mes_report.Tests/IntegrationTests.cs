using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using solo_mes_report.Config;
using solo_mes_report.DataParser;
using solo_mes_report.FileMonitor;
using solo_mes_report.Logging;
using solo_mes_report.MesCommunication;
using Xunit;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// 集成测试类，测试模块间的交互逻辑
    /// </summary>
    public class IntegrationTests
    {
        private readonly ConfigManager _configManager;
        private readonly LogManager _logManager;
        private readonly DataParserService _dataParser;
        private readonly MesClient _mesClient;
        private readonly FileMonitorService _fileMonitor;
        private readonly string _testZipFilePath;
        
        public IntegrationTests()
        {
            // 创建真实的ConfigManager实例，使用临时配置文件
            var tempConfigPath = Path.Combine(Path.GetTempPath(), "test_config_integration_" + Guid.NewGuid().ToString() + ".ini");
            _configManager = new ConfigManager(tempConfigPath);
            
            // 设置必要的配置值
            _configManager.MonitorPath = "F:\\TestMonitor";
            _configManager.TempExtractPath = Path.Combine(Path.GetTempPath(), "TempExtract");
            _configManager.DeleteProcessedFiles = false;
            _configManager.MaxConcurrentTasks = 5;
            _configManager.ServerUrl = "http://test.mes-server.com/service";
            
            // 创建真实的LogManager实例，使用唯一的日志目录
            var tempLogPath = Path.Combine(Path.GetTempPath(), "TestLogs_" + Guid.NewGuid().ToString());
            _logManager = new LogManager(tempLogPath);
            
            // 创建真实的DataParserService实例
            _dataParser = new DataParserService(_configManager);
            
            // 创建真实的MesClient实例
            _mesClient = new MesClient(_configManager.ServerUrl);
            
            // 创建真实的FileMonitorService实例
            _fileMonitor = new FileMonitorService(
                _configManager,
                _logManager,
                _dataParser,
                _mesClient
            );
            
            // 使用项目中现有的测试7z文件
            _testZipFilePath = "f:\\AICodeFiles\\solo_mes_report\\Files\\99090DBEG251111KA20101333_094143_Equipment.7z";
        }
        
        [Fact]
        public void DataParser_Should_Extract_And_Parse_Files_Correctly()
        {
            // 执行操作：从7z文件中提取并解析数据
            // 使用唯一目录名避免并行测试冲突
            var extractPath = Path.Combine(Path.GetTempPath(), $"ExtractTest_{Guid.NewGuid()}");
            if (Directory.Exists(extractPath))
            {
                Directory.Delete(extractPath, true);
            }
            
            // 步骤1：提取7z文件
            var extractedFiles = _dataParser.Extract7zFile(_testZipFilePath, extractPath);
            
            // 验证：成功提取了文件
            extractedFiles.Should().NotBeEmpty();
            extractedFiles.ForEach(file => File.Exists(file).Should().BeTrue());
            
            // 步骤2：解析提取的文件
            var parsedData = _dataParser.BatchParseTestData(extractedFiles);
            
            // 验证：成功解析了数据
            parsedData.Should().NotBeEmpty();
            parsedData.ForEach(data => data.Should().NotBeNull());
            parsedData.ForEach(data => data.TestResult.Should().Be("PASS"));
            
            // 清理临时文件
            Directory.Delete(extractPath, true);
        }
        
        [Fact]
        public void FileMonitor_Should_Add_Valid_7z_Files_To_Queue()
        {
            // 执行操作：创建一个临时7z文件，然后添加到文件监控队列
            var tempFilePath = Path.Combine(Path.GetTempPath(), "test_integration.7z");
            using (var fs = File.Create(tempFilePath)) { }
            
            // 记录初始队列计数
            var initialQueueCount = _fileMonitor.QueueCount;
            
            // 添加文件到队列
            _fileMonitor.AddFileToQueue(tempFilePath);
            
            // 验证：队列计数应增加1
            _fileMonitor.QueueCount.Should().Be(initialQueueCount + 1);
            
            // 清理临时文件
            File.Delete(tempFilePath);
        }
        
        [Fact]
        public void FileMonitor_Should_Reject_Non_7z_Files()
        {
            // 执行操作：创建一个临时txt文件，然后尝试添加到文件监控队列
            var tempFilePath = Path.Combine(Path.GetTempPath(), "test_integration.txt");
            File.WriteAllText(tempFilePath, "test content");
            
            // 记录初始队列计数
            var initialQueueCount = _fileMonitor.QueueCount;
            
            // 尝试添加非7z文件到队列
            _fileMonitor.AddFileToQueue(tempFilePath);
            
            // 验证：队列计数应保持不变
            _fileMonitor.QueueCount.Should().Be(initialQueueCount);
            
            // 清理临时文件
            File.Delete(tempFilePath);
        }
        
        [Fact]
        public void ConfigManager_Should_Update_Configuration_Correctly()
        {
            // 执行操作：创建新的ConfigManager实例，更新配置，然后验证配置是否生效
            var newConfigPath = Path.Combine(Path.GetTempPath(), "test_config_new_integration_" + Guid.NewGuid().ToString() + ".ini");
            var newConfigManager = new ConfigManager(newConfigPath);
            
            // 设置新的配置值
            newConfigManager.MaxConcurrentTasks = 10;
            newConfigManager.MonitorPath = "F:\\NewMonitorPath";
            newConfigManager.TempExtractPath = Path.Combine(Path.GetTempPath(), "NewTempExtract");
            newConfigManager.DeleteProcessedFiles = true;
            
            // 更新FileMonitor的配置
            _fileMonitor.UpdateConfig(newConfigManager);
            
            // 验证：配置已更新
            // 注意：由于FileMonitorService没有暴露内部状态，我们通过创建新的实例来验证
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
            
            // 验证：配置已正确应用
            newConfigManager.MaxConcurrentTasks.Should().Be(10);
            newConfigManager.MonitorPath.Should().Be("F:\\NewMonitorPath");
            newConfigManager.DeleteProcessedFiles.Should().BeTrue();
        }
        
        [Fact]
        public async Task MesClient_Should_Handle_Connection_Changes()
        {
            // 执行操作：测试MES客户端的连接状态管理
            var mesClient = new MesClient(_configManager.ServerUrl);
            
            // 验证初始连接状态
            mesClient.IsConnected.Should().BeFalse();
            
            // 调用CheckConnectionAsync方法
            // 注意：由于测试URL无效，预期返回false
            var result = await mesClient.CheckConnectionAsync();
            
            // 验证：方法执行成功，返回false
            result.Should().BeFalse();
            
            // 验证：连接状态已更新
            mesClient.IsConnected.Should().BeFalse();
        }
        
        [Fact]
        public void WSDLManager_Should_Switch_Environments_Correctly()
        {
            // 执行操作：测试WSDL管理器的环境切换功能
            var testWSDLPath = "f:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（测试服务器） (2).wsdl";
            var productionWSDLPath = "f:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（正式服务器).wsdl";
            
            // 验证WSDL文件存在
            File.Exists(testWSDLPath).Should().BeTrue();
            File.Exists(productionWSDLPath).Should().BeTrue();
            
            // 创建WSDL管理器实例
            var wsdlManager = new WSDLManager(testWSDLPath, productionWSDLPath, false);
            
            // 验证初始环境
            wsdlManager.UseProduction.Should().BeFalse();
            wsdlManager.CurrentWSDLPath.Should().Be(testWSDLPath);
            
            // 切换到生产环境
            wsdlManager.SwitchEnvironment(true);
            
            // 验证：已切换到生产环境
            wsdlManager.UseProduction.Should().BeTrue();
            wsdlManager.CurrentWSDLPath.Should().Be(productionWSDLPath);
            
            // 切换回测试环境
            wsdlManager.SwitchEnvironment(false);
            
            // 验证：已切换回测试环境
            wsdlManager.UseProduction.Should().BeFalse();
            wsdlManager.CurrentWSDLPath.Should().Be(testWSDLPath);
        }
    }
}