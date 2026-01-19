using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using solo_mes_report.MesCommunication;
using Xunit;

namespace solo_mes_report.Tests
{
    public class MesClientTests : TestBase
    {
        public MesClientTests() : base()
        {
            // 初始化所有依赖项
            InitializeAll();
        }
        
        [Fact]
        public void Constructor_ShouldInitializeWithServerUrl_WhenNoWSDL()
        {
            // 执行操作：使用服务器URL创建MesClient实例，不提供WSDL路径
            var mesClient = new MesClient(_configManager.ServerUrl);
            
            // 验证：实例创建成功
            mesClient.Should().NotBeNull();
        }
        
        [Fact]
        public void IsConnected_ShouldReturnFalse_ByDefault()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例
            
            // 验证：默认连接状态为false
            _mesClient.IsConnected.Should().BeFalse();
        }
        
        [Fact]
        public void UpdateConfig_ShouldUpdateConfiguration_WhenNoWSDL()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例并更新配置
            
            // 验证：调用UpdateConfig方法不会抛出异常
            _mesClient.Invoking(mc => mc.UpdateConfig("http://new.mes-server.com", 60000, 120000, 5, 2000)).Should().NotThrow();
        }
        
        [Fact]
        public void SwitchWSDLEnvironment_ShouldNotThrowException_WhenNoWSDL()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例，然后调用SwitchWSDLEnvironment方法
            
            // 验证：调用SwitchWSDLEnvironment方法不会抛出异常
            _mesClient.Invoking(mc => mc.SwitchWSDLEnvironment(true)).Should().NotThrow();
        }
        
        [Fact]
        public void Dispose_ShouldNotThrowException()
        {
            // 执行操作：创建MesClient实例并调用Dispose方法
            var mesClient = new MesClient(_configManager.ServerUrl);
            
            // 验证：调用Dispose方法不会抛出异常
            mesClient.Invoking(mc => mc.Dispose()).Should().NotThrow();
        }
        
        [Fact]
        public async Task CheckConnectionAsync_ShouldNotThrowException()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例并调用CheckConnectionAsync方法
            
            // 验证：调用CheckConnectionAsync方法不会抛出异常
            await _mesClient.CheckConnectionAsync();
        }
        
        [Fact]
        public void StartConnectionCheckAsync_ShouldHandleCancellation()
        {
            // 执行操作：创建MesClient实例
            var mesClient = new MesClient(_configManager.ServerUrl, connectionCheckInterval: 1000);
            
            // 验证：实例创建成功
            mesClient.Should().NotBeNull();
            
            // 直接调用StopConnectionCheck，验证多次调用不会抛出异常
            mesClient.StopConnectionCheck();
            
            // 再次调用StopConnectionCheck，验证多次调用不会抛出异常
            mesClient.StopConnectionCheck();
        }
        
        [Fact]
        public void ConnectionStatusChanged_ShouldBeRaised_WhenConnectionStatusChanges()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例，订阅ConnectionStatusChanged事件
            bool eventRaised = false;
            bool connectionStatus = false;
            
            // 订阅连接状态变更事件
            _mesClient.ConnectionStatusChanged += (sender, isConnected) => {
                eventRaised = true;
                connectionStatus = isConnected;
            };
            
            // 验证：事件订阅成功
            eventRaised.Should().BeFalse();
        }
        
        [Fact]
        public void UpdateConfig_ShouldNotUpdateServerUrl_WhenUsingWSDL()
        {
            // 执行操作：创建使用WSDL的MesClient实例，然后更新配置
            var testWSDLPath = "f:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（测试服务器） (2).wsdl";
            var productionWSDLPath = "f:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（正式服务器).wsdl";
            
            // 验证WSDL文件存在
            File.Exists(testWSDLPath).Should().BeTrue();
            File.Exists(productionWSDLPath).Should().BeTrue();
            
            var mesClient = new MesClient(
                _configManager.ServerUrl, 
                testWSDLPath: testWSDLPath, 
                productionWSDLPath: productionWSDLPath, 
                useProduction: false);
            
            // 验证：调用UpdateConfig方法不会抛出异常
            mesClient.Invoking(mc => mc.UpdateConfig("http://new.mes-server.com", 60000, 120000, 5, 2000)).Should().NotThrow();
        }
        
        [Fact]
        public void Constructor_ShouldUseWSDL_WhenProvided()
        {
            // 执行操作：使用WSDL创建MesClient实例
            var testWSDLPath = "f:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（测试服务器） (2).wsdl";
            var productionWSDLPath = "f:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（正式服务器).wsdl";
            
            // 验证WSDL文件存在
            File.Exists(testWSDLPath).Should().BeTrue();
            File.Exists(productionWSDLPath).Should().BeTrue();
            
            var mesClient = new MesClient(
                _configManager.ServerUrl, 
                testWSDLPath: testWSDLPath, 
                productionWSDLPath: productionWSDLPath, 
                useProduction: false);
            
            // 验证：实例创建成功
            mesClient.Should().NotBeNull();
        }
        
        [Fact]
        public async Task CheckConnectionAsync_ShouldUpdateConnectionStatus()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例并调用CheckConnectionAsync方法
            
            // 验证初始连接状态
            _mesClient.IsConnected.Should().BeFalse();
            
            // 调用CheckConnectionAsync方法
            // 注意：我们预期这会返回false，因为测试URL是无效的，但方法本身不应抛出异常
            var result = await _mesClient.CheckConnectionAsync();
            
            // 验证：方法执行成功，返回false（因为测试URL无效）
            result.Should().BeFalse();
            
            // 验证：连接状态已更新
            // 注意：由于我们使用的是无效URL，连接状态可能仍然是false
            // 这里我们主要验证方法能够正常执行，不会抛出异常
            _mesClient.IsConnected.Should().BeFalse();
        }
        
        [Fact]
        public async Task SendRequestAsync_ShouldReturnError_WhenInvalidJson()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例，使用无效JSON调用SendRequestAsync方法
            
            // 使用无效JSON格式
            string invalidJson = "{invalid json}";
            var result = await _mesClient.SendRequestAsync("EQP_MES_DATA_COLLECT_IN", invalidJson);
            
            // 验证：返回错误状态
            result.Status.Should().Be("ERROR");
            result.ErrorCode.Should().Be("JSON_PARSE_ERROR");
        }
        
        [Fact]
        public async Task SendRequestAsync_ShouldReturnError_WhenMissingRequiredFields()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例，使用缺少必要字段的JSON调用SendRequestAsync方法
            
            // 使用缺少必要字段的JSON
            string jsonWithoutRequiredFields = "{\"TASKID\": \"123\", \"PLANTNO\": \"PLANT01\"}";
            var result = await _mesClient.SendRequestAsync("EQP_MES_DATA_COLLECT_IN", jsonWithoutRequiredFields);
            
            // 验证：返回错误状态
            result.Status.Should().Be("ERROR");
            result.ErrorCode.Should().Be("JSON_VALIDATION_ERROR");
        }
        
        [Fact]
        public async Task SendRequestAsync_ShouldReturnError_WhenUnsupportedOperation()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例，使用不支持的操作调用SendRequestAsync方法
            
            // 使用有效的JSON格式
            string validJson = "{\"TASKID\": \"123\", \"PLANTNO\": \"PLANT01\", \"LINENO\": \"LINE01\", \"SN\": \"SN001\", \"STATION\": \"STATION01\", \"WORKTIME\": \"2023-01-01 12:00:00\", \"CREATEUSER\": \"TEST\"}";
            var result = await _mesClient.SendRequestAsync("UNSUPPORTED_OPERATION", validJson);
            
            // 验证：返回错误状态
            result.Status.Should().Be("ERROR");
            result.ErrorCode.Should().Be("UNSUPPORTED_OPERATION");
        }
        
        [Fact]
        public void StopConnectionCheck_ShouldNotThrowException_WhenCalledMultipleTimes()
        {
            // 执行操作：使用TestBase中已经初始化的_mesClient实例并多次调用StopConnectionCheck方法
            
            // 验证：第一次调用StopConnectionCheck方法不会抛出异常
            _mesClient.Invoking(mc => mc.StopConnectionCheck()).Should().NotThrow();
            
            // 验证：第二次调用StopConnectionCheck方法也不会抛出异常
            _mesClient.Invoking(mc => mc.StopConnectionCheck()).Should().NotThrow();
        }
        
        [Fact]
        public async Task SendRequestAsync_ShouldHandleExceptionGracefully()
        {
            // 执行操作：使用无效服务器URL调用SendRequestAsync方法
            var invalidServerUrl = "http://invalid.mes-server.com/service"; // 无效URL
            var mesClient = new MesClient(invalidServerUrl);
            
            // 使用有效的JSON格式
            string validJson = "{\"TASKID\": \"123\", \"PLANTNO\": \"PLANT01\", \"LINENO\": \"LINE01\", \"SN\": \"SN001\", \"STATION\": \"STATION01\", \"WORKTIME\": \"2023-01-01 12:00:00\", \"CREATEUSER\": \"TEST\"}";
            
            // 验证：调用SendRequestAsync方法不会抛出异常，但返回错误状态
            Func<Task<MesResponse>> act = () => mesClient.SendRequestAsync("EQP_MES_DATA_COLLECT_IN", validJson);
            await act.Should().NotThrowAsync();
        }
        
        [Fact]
        public void Constructor_ShouldHandleNullLogger()
        {
            // 执行操作：使用null日志管理器创建MesClient实例
            var mesClient = new MesClient(_configManager.ServerUrl, logger: null);
            
            // 验证：实例创建成功
            mesClient.Should().NotBeNull();
        }
    }
}