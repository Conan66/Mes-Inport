using System;
using System.IO;
using NLog;
using NLog.Config;
using NLog.Layouts;
using NLog.Targets;

namespace solo_mes_report.Logging
{
    /// <summary>
    /// 日志管理器类，用于处理日志记录功能
    /// </summary>
    public class LogManager
    {
        // NLog日志器实例
        private readonly Logger _logger;
        
        /// <summary>
        /// 构造函数，初始化日志管理器
        /// </summary>
        /// <param name="logPath">日志保存路径</param>
        /// <param name="logLevel">日志级别（Info/Warn/Error/Debug）</param>
        public LogManager(string logPath = "Logs", string logLevel = "Info")
        {
            // 确保日志目录存在
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            
            // 配置NLog
            ConfigureNLog(logPath, logLevel);
            
            // 获取日志器实例
            _logger = NLog.LogManager.GetCurrentClassLogger();
        }
        
        /// <summary>
        /// 配置NLog
        /// </summary>
        /// <param name="logPath">日志保存路径</param>
        /// <param name="logLevel">日志级别</param>
        private void ConfigureNLog(string logPath, string logLevel)
        {
            // 创建配置实例
            var config = new LoggingConfiguration();
            
            // 创建日志目标
            var fileTarget = CreateFileTarget(logPath);
            var consoleTarget = CreateConsoleTarget();
            
            // 添加目标到配置
            config.AddTarget("file", fileTarget);
            config.AddTarget("console", consoleTarget);
            
            // 设置日志规则
            var rule1 = new LoggingRule("*", LogLevel.FromString(logLevel), fileTarget);
            var rule2 = new LoggingRule("*", LogLevel.FromString(logLevel), consoleTarget);
            
            config.LoggingRules.Add(rule1);
            config.LoggingRules.Add(rule2);
            
            // 应用配置
            NLog.LogManager.Configuration = config;
        }
        
        /// <summary>
        /// 创建文件日志目标
        /// </summary>
        /// <param name="logPath">日志保存路径</param>
        /// <returns>文件日志目标</returns>
        private FileTarget CreateFileTarget(string logPath)
        {
            // 日志文件布局
            var layout = new SimpleLayout("${longdate} | ${level:uppercase=true} | ${logger} | ${message} ${exception:format=tostring}");
            
            // 创建文件目标
            var fileTarget = new FileTarget
            {
                Name = "file",
                FileName = Path.Combine(logPath, "MESCollector_${shortdate}.log"),
                ArchiveFileName = Path.Combine(logPath, "MESCollector_${shortdate}.zip"),
                ArchiveEvery = FileArchivePeriod.Day,
                MaxArchiveFiles = 30, // 保留30天日志
                Layout = layout
            };
            
            return fileTarget;
        }
        
        /// <summary>
        /// 创建控制台日志目标
        /// </summary>
        /// <returns>控制台日志目标</returns>
        private ConsoleTarget CreateConsoleTarget()
        {
            return new ConsoleTarget
            {
                Name = "console",
                Layout = new SimpleLayout("${longdate} | ${level:uppercase=true} | ${logger} | ${message}")
            };
        }
        
        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="logPath">日志保存路径</param>
        /// <param name="logLevel">日志级别</param>
        public void UpdateConfig(string logPath, string logLevel)
        {
            // 重新配置NLog
            ConfigureNLog(logPath, logLevel);
        }
        
        #region 日志记录方法
        /// <summary>
        /// 记录调试日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Debug(string message, Exception exception = null)
        {
            _logger.Debug(exception, message);
        }
        
        /// <summary>
        /// 记录信息日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Info(string message, Exception exception = null)
        {
            _logger.Info(exception, message);
        }
        
        /// <summary>
        /// 记录警告日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Warn(string message, Exception exception = null)
        {
            _logger.Warn(exception, message);
        }
        
        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Error(string message, Exception exception = null)
        {
            _logger.Error(exception, message);
        }
        
        /// <summary>
        /// 记录致命错误日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Fatal(string message, Exception exception = null)
        {
            _logger.Fatal(exception, message);
        }
        
        /// <summary>
        /// 记录连接状态日志
        /// </summary>
        /// <param name="message">连接状态消息</param>
        /// <param name="isConnected">是否连接成功</param>
        public void Connection(string message, bool isConnected = true)
        {
            string status = isConnected ? "CONNECTED" : "DISCONNECTED";
            _logger.Info($"[CONNECTION] {status} | {message}");
        }
        
        /// <summary>
        /// 记录概览日志
        /// </summary>
        /// <param name="message">概览消息</param>
        public void Overview(string message)
        {
            _logger.Info($"[OVERVIEW] {message}");
        }
        
        /// <summary>
        /// 记录详细日志
        /// </summary>
        /// <param name="message">详细消息</param>
        public void Detail(string message)
        {
            _logger.Debug($"[DETAIL] {message}");
        }
        #endregion
    }
}
