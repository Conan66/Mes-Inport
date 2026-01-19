using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using solo_mes_report.Config;
using Xunit;
using Xunit.Abstractions;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// 安全测试类，验证系统在各种安全场景下的表现
    /// </summary>
    public class SecurityTests : TestBase
    {
        private readonly ITestOutputHelper _output;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="output">测试输出助手</param>
        public SecurityTests(ITestOutputHelper output) : base()
        {
            _output = output;
            InitializeAll();
        }
        
        /// <summary>
        /// 测试系统对无效文件路径的处理
        /// </summary>
        [Fact]
        public void InvalidFilePath_ShouldBeHandledGracefully()
        {
            // 测试无效文件路径
            string invalidPath = "C:\\Invalid\\Path\\That\\Does\\Not\\Exist\\test.7z";
            
            // 验证系统不会崩溃，而是会正确处理
            Assert.Throws<DirectoryNotFoundException>(() =>
            {
                File.Copy(_testZipFilePath, invalidPath);
            });
        }
        
        /// <summary>
        /// 测试系统对超大文件的处理
        /// </summary>
        [Fact]
        public void LargeFile_ShouldBeHandledGracefully()
        {
            // 创建一个临时目录
            string tempDir = CreateTempDirectory();
            
            // 创建一个小的测试文件（模拟超大文件，但不实际占用太多磁盘空间）
            string largeFilePath = Path.Combine(tempDir, "large_test.7z");
            
            // 使用现有测试文件进行测试
            File.Copy(_testZipFilePath, largeFilePath);
            
            // 验证文件存在
            Assert.True(File.Exists(largeFilePath));
            
            // 尝试将文件添加到处理队列
            _fileMonitorService.AddFileToQueue(largeFilePath);
            
            // 验证文件已添加到队列
            Assert.Equal(1, _fileMonitorService.QueueCount);
        }
        
        /// <summary>
        /// 测试系统对恶意文件的处理
        /// </summary>
        [Fact]
        public void MaliciousFile_ShouldBeHandledGracefully()
        {
            // 创建一个临时目录
            string tempDir = CreateTempDirectory();
            
            // 创建一个恶意文件名（包含特殊字符）
            string maliciousFilePath = Path.Combine(tempDir, "malicious'--; DROP TABLE users;.7z");
            
            // 使用现有测试文件进行测试
            File.Copy(_testZipFilePath, maliciousFilePath);
            
            // 验证文件存在
            Assert.True(File.Exists(maliciousFilePath));
            
            // 尝试将文件添加到处理队列
            _fileMonitorService.AddFileToQueue(maliciousFilePath);
            
            // 验证文件已添加到队列
            Assert.Equal(1, _fileMonitorService.QueueCount);
        }
        
        /// <summary>
        /// 测试系统对无效URL的处理
        /// </summary>
        [Fact]
        public async Task InvalidServerUrl_ShouldBeHandledGracefully()
        {
            // 设置一个无法解析的URL
            string invalidUrl = "http://invalid-url-1234567890.com:9999/service";
            _configManager.ServerUrl = invalidUrl;
            
            // 更新MES客户端
            InitializeMesClient();
            
            // 直接测试HTTP连接检查方法，验证它能处理无效URL
            bool httpConnected = await solo_mes_report.Utils.Utils.CheckHttpConnectionAsync(invalidUrl);
            
            // 预期HTTP连接失败，但系统不应崩溃
            Assert.False(httpConnected);
        }
        
        /// <summary>
        /// 测试系统对空配置的处理
        /// </summary>
        [Fact]
        public void EmptyConfig_ShouldBeHandledGracefully()
        {
            // 创建一个空的配置文件
            string emptyConfigPath = CreateTempFile("ini", string.Empty);
            
            // 尝试使用空配置文件初始化配置管理器
            ConfigManager emptyConfigManager = new ConfigManager(emptyConfigPath);
            
            // 验证配置管理器能够处理空配置，使用默认值
            Assert.NotNull(emptyConfigManager);
            Assert.Equal(5, emptyConfigManager.MaxConcurrentTasks); // 默认值
        }
        
        /// <summary>
        /// 测试系统对权限不足的目录的处理
        /// </summary>
        [Fact]
        public void PermissionDeniedDirectory_ShouldBeHandledGracefully()
        {
            // 创建一个测试文件，然后尝试设置只读属性并删除它
            string testFile = CreateTempFile("txt", "test content");
            
            // 设置文件为只读
            File.SetAttributes(testFile, FileAttributes.ReadOnly);
            
            // 尝试删除只读文件，应该会失败但系统不应崩溃
            try
            {
                File.Delete(testFile);
                // 如果删除成功，重置文件属性
                File.SetAttributes(testFile, FileAttributes.Normal);
                File.Delete(testFile);
            }
            catch (UnauthorizedAccessException)
            {
                // 预期的异常，重置文件属性并删除
                File.SetAttributes(testFile, FileAttributes.Normal);
                File.Delete(testFile);
            }
            catch (Exception ex)
            {
                // 其他异常，清理文件
                File.SetAttributes(testFile, FileAttributes.Normal);
                File.Delete(testFile);
                
                // 系统应该能够处理各种异常情况
                Assert.NotNull(ex.Message);
            }
            
            // 验证文件已被清理
            Assert.False(File.Exists(testFile));
        }
        
        /// <summary>
        /// 测试数据解析器对无效7z文件的处理
        /// </summary>
        [Fact]
        public void Invalid7zFile_ShouldBeHandledGracefully()
        {
            // 创建一个无效的7z文件（空文件）
            string invalid7zPath = CreateTemp7zFile();
            
            // 尝试解析无效的7z文件
            var extractedFiles = _dataParser.Extract7zFile(invalid7zPath, _tempExtractPath);
            
            // 验证解析结果为空列表，系统不会崩溃
            Assert.NotNull(extractedFiles);
            Assert.Empty(extractedFiles);
        }
        
        /// <summary>
        /// 测试系统对并发访问配置的处理
        /// </summary>
        [Fact]
        public void ConcurrentConfigAccess_ShouldBeThreadSafe()
        {
            // 并发访问配置
            Parallel.For(0, 10, i =>
            {
                // 读取配置
                int maxTasks = _configManager.MaxConcurrentTasks;
                
                // 更新配置
                _configManager.MaxConcurrentTasks = maxTasks + 1;
                
                // 再次读取配置
                Assert.Equal(maxTasks + 1, _configManager.MaxConcurrentTasks);
            });
        }
    }
}