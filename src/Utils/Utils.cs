using System;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace solo_mes_report.Utils
{
    /// <summary>
    /// 通用工具类，包含各种常用的工具函数
    /// </summary>
    public static class Utils
    {
        #region 连接检测工具
        /// <summary>
        /// 检查与服务器的连接状态（HTTP HEAD请求）
        /// </summary>
        /// <param name="url">服务器URL</param>
        /// <param name="timeout">超时时间（毫秒）</param>
        /// <returns>连接是否成功</returns>
        public static async Task<bool> CheckHttpConnectionAsync(string url, int timeout = 5000)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(timeout);
                    
                    // 使用HEAD请求检测连接，减少数据传输
                    var response = await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, url));
                    
                    // 只要返回状态码不是错误，就认为连接成功
                    return (int)response.StatusCode < 400;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// 检查TCP连接
        /// </summary>
        /// <param name="host">主机名或IP地址</param>
        /// <param name="port">端口号</param>
        /// <param name="timeout">超时时间（毫秒）</param>
        /// <returns>连接是否成功</returns>
        public static async Task<bool> CheckTcpConnectionAsync(string host, int port, int timeout = 5000)
        {
            try
            {
                using (var tcpClient = new TcpClient())
                {
                    var connectTask = tcpClient.ConnectAsync(host, port);
                    var timeoutTask = Task.Delay(timeout);
                    
                    // 等待连接完成或超时
                    var completedTask = await Task.WhenAny(connectTask, timeoutTask);
                    
                    if (completedTask == timeoutTask)
                    {
                        // 超时
                        return false;
                    }
                    
                    // 确保连接任务已完成
                    await connectTask;
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// 从URL中提取主机名和端口号
        /// </summary>
        /// <param name="url">URL地址</param>
        /// <param name="host">提取的主机名</param>
        /// <param name="port">提取的端口号</param>
        /// <returns>是否提取成功</returns>
        public static bool ExtractHostAndPort(string url, out string host, out int port)
        {
            host = string.Empty;
            port = 80;
            
            try
            {
                var uri = new Uri(url);
                host = uri.Host;
                port = uri.Port;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion
        
        #region 字符串处理工具
        /// <summary>
        /// 从字符串中提取特定模式的数据
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <param name="pattern">正则表达式模式</param>
        /// <returns>匹配到的数据，未匹配到返回null</returns>
        public static string ExtractData(string input, string pattern)
        {
            try
            {
                var match = Regex.Match(input, pattern);
                return match.Success ? match.Groups[1].Value : null;
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        /// <summary>
        /// 验证字符串是否符合指定的正则表达式模式
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <param name="pattern">正则表达式模式</param>
        /// <returns>是否符合模式</returns>
        public static bool ValidatePattern(string input, string pattern)
        {
            try
            {
                return Regex.IsMatch(input, pattern);
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        /// <summary>
        /// 安全地将字符串转换为整数
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>转换后的整数，转换失败返回默认值</returns>
        public static int SafeParseInt(string input, int defaultValue = 0)
        {
            return int.TryParse(input, out int result) ? result : defaultValue;
        }
        
        /// <summary>
        /// 安全地将字符串转换为浮点数
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>转换后的浮点数，转换失败返回默认值</returns>
        public static double SafeParseDouble(string input, double defaultValue = 0.0)
        {
            return double.TryParse(input, out double result) ? result : defaultValue;
        }
        #endregion
        
        #region 文件处理工具
        /// <summary>
        /// 确保目录存在，如果不存在则创建
        /// </summary>
        /// <param name="directoryPath">目录路径</param>
        public static void EnsureDirectoryExists(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
        
        /// <summary>
        /// 删除指定目录下的所有临时文件
        /// </summary>
        /// <param name="tempDirectory">临时目录路径</param>
        /// <param name="pattern">文件匹配模式，默认删除所有文件</param>
        public static void CleanupTempFiles(string tempDirectory, string pattern = "*")
        {
            try
            {
                if (Directory.Exists(tempDirectory))
                {
                    var files = Directory.GetFiles(tempDirectory, pattern);
                    foreach (var file in files)
                    {
                        File.Delete(file);
                    }
                }
            }
            catch (Exception)
            {
                // 忽略清理过程中的异常
            }
        }
        
        /// <summary>
        /// 获取文件的扩展名（不包含点）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>文件扩展名</returns>
        public static string GetFileExtension(string filePath)
        {
            return Path.GetExtension(filePath).TrimStart('.');
        }
        
        /// <summary>
        /// 获取文件名（不包含路径和扩展名）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>文件名</returns>
        public static string GetFileNameWithoutExtension(string filePath)
        {
            return Path.GetFileNameWithoutExtension(filePath);
        }
        #endregion
        
        #region 日期时间处理工具
        /// <summary>
        /// 获取当前时间的格式化字符串
        /// </summary>
        /// <param name="format">日期时间格式，默认：yyyy-MM-dd HH:mm:ss</param>
        /// <returns>格式化后的日期时间字符串</returns>
        public static string GetCurrentDateTimeString(string format = "yyyy-MM-dd HH:mm:ss")
        {
            return DateTime.Now.ToString(format);
        }
        
        /// <summary>
        /// 从文件名中提取日期时间
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <returns>提取的日期时间，提取失败返回当前时间</returns>
        public static DateTime ExtractDateTimeFromFileName(string fileName)
        {
            try
            {
                // 假设文件名格式为：99090DBEG251111KA20101333_094143_Equipment.7z
                // 提取日期时间部分：20101333_094143
                var match = Regex.Match(fileName, @"(\d{8})_(\d{6})");
                if (match.Success)
                {
                    string dateStr = match.Groups[1].Value;
                    string timeStr = match.Groups[2].Value;
                    
                    // 格式化为：2020-10-13 09:41:43
                    string formattedDateTime = $"20{dateStr.Substring(0, 2)}-{dateStr.Substring(2, 2)}-{dateStr.Substring(4, 2)} {timeStr.Substring(0, 2)}:{timeStr.Substring(2, 2)}:{timeStr.Substring(4, 2)}";
                    
                    return DateTime.Parse(formattedDateTime);
                }
                
                return DateTime.Now;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }
        #endregion
        
        #region 异常处理工具
        /// <summary>
        /// 获取异常的完整堆栈信息
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <returns>完整的异常信息字符串</returns>
        public static string GetFullExceptionInfo(Exception ex)
        {
            if (ex == null)
            {
                return string.Empty;
            }
            
            return $"Exception: {ex.Message}\nStack Trace: {ex.StackTrace}\n{GetFullExceptionInfo(ex.InnerException)}";
        }
        #endregion
        
        #region 重试机制
        /// <summary>
        /// 带重试机制的异步操作执行
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="func">要执行的异步函数</param>
        /// <param name="maxRetries">最大重试次数</param>
        /// <param name="initialDelayMs">初始重试延迟（毫秒）</param>
        /// <returns>执行结果</returns>
        public static async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> func, int maxRetries = 3, int initialDelayMs = 1000)
        {
            int retryCount = 0;
            int delayMs = initialDelayMs;
            
            while (true)
            {
                try
                {
                    return await func();
                }
                catch (Exception)
                {
                    retryCount++;
                    if (retryCount > maxRetries)
                    {
                        throw;
                    }
                    
                    // 指数退避重试
                    await Task.Delay(delayMs);
                    delayMs *= 2;
                }
            }
        }
        #endregion
    }
}
