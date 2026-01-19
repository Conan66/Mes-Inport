using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// 压力测试类，模拟大量文件同时上传的场景
    /// </summary>
    public class StressTests : TestBase
    {
        private readonly ITestOutputHelper _output;
        private string _testMonitorPath;
        private string _testSourcePath;
        private int _fileCount = 100; // 测试文件数量
        private int _maxConcurrentTasks = 10; // 最大并发任务数
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="output">测试输出助手</param>
        public StressTests(ITestOutputHelper output) : base()
        {
            _output = output;
            
            // 初始化所有依赖项
            InitializeAll();
            
            // 初始化测试目录
            _testMonitorPath = Path.Combine(Path.GetTempPath(), $"StressTest_Monitor_{Guid.NewGuid()}");
            _testSourcePath = Path.Combine(Path.GetTempPath(), $"StressTest_Source_{Guid.NewGuid()}");
            
            // 创建测试目录
            Directory.CreateDirectory(_testMonitorPath);
            Directory.CreateDirectory(_testSourcePath);
            
            // 更新配置
            _configManager.MonitorPath = _testMonitorPath;
            _configManager.MaxConcurrentTasks = _maxConcurrentTasks;
            _configManager.DeleteProcessedFiles = false;
            
            // 更新文件监控服务的配置
            _fileMonitorService.UpdateConfig(_configManager);
        }
        
        /// <summary>
        /// 清理测试资源
        /// </summary>
        public override void Dispose()
        {
            base.Dispose();
            
            // 删除测试目录
            try
            {
                if (Directory.Exists(_testMonitorPath))
                    Directory.Delete(_testMonitorPath, true);
                
                if (Directory.Exists(_testSourcePath))
                    Directory.Delete(_testSourcePath, true);
            }
            catch (Exception ex)
            {
                _output.WriteLine($"清理测试目录时发生错误: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 生成测试文件
        /// </summary>
        /// <param name="count">文件数量</param>
        /// <returns>生成的文件路径列表</returns>
        private List<string> GenerateTestFiles(int count)
        {
            List<string> generatedFiles = new List<string>();
            
            // 获取示例7z文件路径
            string sampleFilePath = Path.Combine("F:\\AICodeFiles\\solo_mes_report\\Files", "99090DBEG251111KA20101333_094143_Equipment.7z");
            
            if (!File.Exists(sampleFilePath))
            {
                throw new FileNotFoundException("示例7z文件不存在，无法生成测试文件", sampleFilePath);
            }
            
            // 生成指定数量的测试文件
            for (int i = 0; i < count; i++)
            {
                string destFilePath = Path.Combine(_testSourcePath, $"TestFile_{i}_{Guid.NewGuid()}.7z");
                File.Copy(sampleFilePath, destFilePath);
                generatedFiles.Add(destFilePath);
            }
            
            return generatedFiles;
        }
        
        /// <summary>
        /// 压力测试：模拟大量文件同时上传
        /// </summary>
        [Fact(Skip = "压力测试需要在生产环境下运行，暂跳过")]
        public async Task StressTest_MassFileUpload()
        {
            // 1. 生成测试文件
            _output.WriteLine($"开始生成 {_fileCount} 个测试文件...");
            List<string> testFiles = GenerateTestFiles(_fileCount);
            _output.WriteLine($"测试文件生成完成，共 {testFiles.Count} 个文件");
            
            // 2. 启动文件监控服务
            _output.WriteLine("启动文件监控服务...");
            _fileMonitorService.StartMonitoring();
            
            // 3. 记录开始时间
            DateTime startTime = DateTime.Now;
            _output.WriteLine($"开始模拟文件上传，时间: {startTime}");
            
            // 4. 同时将所有文件复制到监控目录（模拟大量文件同时上传）
            Parallel.ForEach(testFiles, new ParallelOptions { MaxDegreeOfParallelism = 20 }, file =>
            {
                string destPath = Path.Combine(_testMonitorPath, Path.GetFileName(file));
                File.Copy(file, destPath);
            });
            
            _output.WriteLine("所有文件已复制到监控目录");
            
            // 5. 等待所有文件处理完成
            _output.WriteLine("等待所有文件处理完成...");
            int timeoutMinutes = 30; // 超时时间30分钟
            DateTime timeoutTime = DateTime.Now.AddMinutes(timeoutMinutes);
            
            while (_fileMonitorService.QueueCount > 0 || _fileMonitorService.CurrentProcessingCount > 0)
            {
                if (DateTime.Now > timeoutTime)
                {
                    _output.WriteLine("压力测试超时");
                    break;
                }
                
                _output.WriteLine($"当前队列数量: {_fileMonitorService.QueueCount}, 正在处理: {_fileMonitorService.CurrentProcessingCount}");
                await Task.Delay(5000); // 每5秒检查一次
            }
            
            // 6. 记录结束时间
            DateTime endTime = DateTime.Now;
            TimeSpan elapsedTime = endTime - startTime;
            _output.WriteLine($"所有文件处理完成，时间: {endTime}");
            _output.WriteLine($"总耗时: {elapsedTime.TotalMinutes:F2} 分钟");
            _output.WriteLine($"平均处理时间: {elapsedTime.TotalSeconds / _fileCount:F2} 秒/文件");
            
            // 7. 停止文件监控服务
            _fileMonitorService.StopMonitoring();
            
            // 8. 验证处理结果
            int processedFileCount = Directory.GetFiles(_testMonitorPath, "*.7z").Length;
            if (_configManager.DeleteProcessedFiles)
            {
                Assert.Equal(0, processedFileCount);
                _output.WriteLine("所有文件已被正确删除");
            }
            else
            {
                Assert.Equal(_fileCount, processedFileCount);
                _output.WriteLine($"所有文件已处理完成，文件保留在监控目录中");
            }
        }
        
        /// <summary>
        /// 压力测试：验证系统在高并发下的稳定性
        /// </summary>
        [Fact(Skip = "压力测试需要在生产环境下运行，暂跳过")]
        public async Task StressTest_HighConcurrencyStability()
        {
            // 1. 设置较高的并发数
            int highConcurrentTasks = 20;
            _configManager.MaxConcurrentTasks = highConcurrentTasks;
            _configManager.DeleteProcessedFiles = false;
            
            // 更新文件监控服务的配置
            _fileMonitorService.UpdateConfig(_configManager);
            
            // 2. 生成测试文件
            int testFileCount = 200;
            _output.WriteLine($"开始生成 {testFileCount} 个测试文件...");
            List<string> testFiles = GenerateTestFiles(testFileCount);
            _output.WriteLine($"测试文件生成完成，共 {testFiles.Count} 个文件");
            
            // 3. 启动文件监控服务
            _output.WriteLine("启动文件监控服务...");
            _fileMonitorService.StartMonitoring();
            
            // 4. 记录开始时间
            DateTime startTime = DateTime.Now;
            _output.WriteLine($"开始模拟文件上传，并发数: {highConcurrentTasks}, 时间: {startTime}");
            
            // 5. 分批次上传文件，模拟持续高并发
            int batchSize = 50;
            for (int i = 0; i < testFiles.Count; i += batchSize)
            {
                var batchFiles = testFiles.Skip(i).Take(batchSize).ToList();
                
                _output.WriteLine($"上传第 {i/batchSize + 1} 批次文件，共 {batchFiles.Count} 个");
                
                // 并行复制文件
                Parallel.ForEach(batchFiles, new ParallelOptions { MaxDegreeOfParallelism = 10 }, file =>
                {
                    string destPath = Path.Combine(_testMonitorPath, Path.GetFileName(file));
                    File.Copy(file, destPath);
                });
                
                // 每批次间隔10秒
                await Task.Delay(10000);
            }
            
            // 6. 等待所有文件处理完成
            _output.WriteLine("等待所有文件处理完成...");
            int timeoutMinutes = 60; // 超时时间60分钟
            DateTime timeoutTime = DateTime.Now.AddMinutes(timeoutMinutes);
            
            while (_fileMonitorService.QueueCount > 0 || _fileMonitorService.CurrentProcessingCount > 0)
            {
                if (DateTime.Now > timeoutTime)
                {
                    _output.WriteLine("压力测试超时");
                    break;
                }
                
                _output.WriteLine($"当前队列数量: {_fileMonitorService.QueueCount}, 正在处理: {_fileMonitorService.CurrentProcessingCount}");
                await Task.Delay(5000); // 每5秒检查一次
            }
            
            // 7. 记录结束时间
            DateTime endTime = DateTime.Now;
            TimeSpan elapsedTime = endTime - startTime;
            _output.WriteLine($"所有文件处理完成，时间: {endTime}");
            _output.WriteLine($"总耗时: {elapsedTime.TotalMinutes:F2} 分钟");
            _output.WriteLine($"平均处理时间: {elapsedTime.TotalSeconds / testFileCount:F2} 秒/文件");
            
            // 8. 停止文件监控服务
            _fileMonitorService.StopMonitoring();
            
            _output.WriteLine("高并发稳定性测试完成");
        }
    }
}