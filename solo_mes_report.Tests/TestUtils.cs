using System;
using System.IO;
using System.Text;
using solo_mes_report.Config;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// 测试工具类，提供通用的测试辅助方法
    /// </summary>
    public static class TestUtils
    {
        /// <summary>
        /// 生成随机字符串
        /// </summary>
        /// <param name="length">字符串长度</param>
        /// <returns>随机字符串</returns>
        public static string GenerateRandomString(int length = 10)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringBuilder = new StringBuilder(length);
            var random = new Random();
            
            for (int i = 0; i < length; i++)
            {
                stringBuilder.Append(chars[random.Next(chars.Length)]);
            }
            
            return stringBuilder.ToString();
        }
        
        /// <summary>
        /// 生成包含测试结束标记的有效测试内容
        /// </summary>
        /// <param name="result">测试结果，如"PASS"或"FAIL"</param>
        /// <returns>有效的测试内容</returns>
        public static string GenerateValidTestContent(string result = "PASS")
        {
            return $"Test content {DateTime.Now} END TEST EndTest {result} Test Value: 123.45 Pa";
        }
        
        /// <summary>
        /// 生成不包含测试结束标记的无效测试内容
        /// </summary>
        /// <returns>无效的测试内容</returns>
        public static string GenerateInvalidTestContent()
        {
            return $"Invalid test content {DateTime.Now} without end mark";
        }
        
        /// <summary>
        /// 创建测试用的配置文件
        /// </summary>
        /// <param name="configPath">配置文件路径</param>
        /// <param name="configManager">配置管理器实例</param>
        public static void CreateTestConfigFile(string configPath, ConfigManager configManager)
        {
            // 设置默认配置
            configManager.MaxConcurrentTasks = 5;
            configManager.MonitorPath = "F:\\TestMonitor";
            configManager.TempExtractPath = Path.Combine(Path.GetTempPath(), "TempExtract");
            configManager.DeleteProcessedFiles = false;
            configManager.ServerUrl = "http://test.mes-server.com/service";
            configManager.ProductModel = "BG02 B03后盖";
            configManager.TestItem = "气密性测试";
        }
        
        /// <summary>
        /// 验证文件是否存在
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>文件是否存在</returns>
        public static bool FileExistsWithRetry(string filePath, int retryCount = 3, int retryDelayMs = 100)
        {
            for (int i = 0; i < retryCount; i++)
            {
                if (File.Exists(filePath))
                {
                    return true;
                }
                System.Threading.Thread.Sleep(retryDelayMs);
            }
            return File.Exists(filePath);
        }
        
        /// <summary>
        /// 验证目录是否存在
        /// </summary>
        /// <param name="dirPath">目录路径</param>
        /// <returns>目录是否存在</returns>
        public static bool DirectoryExistsWithRetry(string dirPath, int retryCount = 3, int retryDelayMs = 100)
        {
            for (int i = 0; i < retryCount; i++)
            {
                if (Directory.Exists(dirPath))
                {
                    return true;
                }
                System.Threading.Thread.Sleep(retryDelayMs);
            }
            return Directory.Exists(dirPath);
        }
        
        /// <summary>
        /// 清理目录，支持重试机制
        /// </summary>
        /// <param name="dirPath">目录路径</param>
        public static void CleanupDirectoryWithRetry(string dirPath, int retryCount = 3, int retryDelayMs = 100)
        {
            if (!Directory.Exists(dirPath))
            {
                return;
            }
            
            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    Directory.Delete(dirPath, true);
                    return;
                }
                catch (IOException)
                {
                    // 文件可能被占用，等待后重试
                    System.Threading.Thread.Sleep(retryDelayMs);
                }
            }
            
            // 最后一次尝试，不捕获异常
            Directory.Delete(dirPath, true);
        }
        
        /// <summary>
        /// 清理文件，支持重试机制
        /// </summary>
        /// <param name="filePath">文件路径</param>
        public static void CleanupFileWithRetry(string filePath, int retryCount = 3, int retryDelayMs = 100)
        {
            if (!File.Exists(filePath))
            {
                return;
            }
            
            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    File.Delete(filePath);
                    return;
                }
                catch (IOException)
                {
                    // 文件可能被占用，等待后重试
                    System.Threading.Thread.Sleep(retryDelayMs);
                }
            }
            
            // 最后一次尝试，不捕获异常
            File.Delete(filePath);
        }
    }
}