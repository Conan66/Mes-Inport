using System;
using System.IO;

namespace solo_mes_report.Config
{
    /// <summary>
    /// 配置管理器类，用于处理INI配置文件的读取和写入
    /// </summary>
    public class ConfigManager
    {
        // 配置文件路径
        private readonly string _configPath;

        /// <summary>
        /// 构造函数，初始化配置管理器
        /// </summary>
        /// <param name="configFilePath">配置文件路径，默认使用当前目录下的config.ini</param>
        public ConfigManager(string configFilePath = "config.ini")
        {
            _configPath = configFilePath;
            
            // 如果配置文件不存在，创建默认配置文件
            if (!File.Exists(_configPath))
            {
                CreateDefaultConfig();
            }
        }

        /// <summary>
        /// 创建默认配置文件
        /// </summary>
        private void CreateDefaultConfig()
        {
            // 写入默认配置
            using (StreamWriter writer = new StreamWriter(_configPath))
            {
                writer.WriteLine("[FileMonitor]");
                writer.WriteLine("MonitorPath=F:\\Data\\TestResults");
                writer.WriteLine("TempExtractPath=F:\\Data\\Temp");
                writer.WriteLine("CheckInterval=5000");
                writer.WriteLine("MaxConcurrentTasks=5");
                writer.WriteLine("DeleteProcessedFiles=false");
                
                writer.WriteLine("\n[MESServer]");
                writer.WriteLine("ServerUrl=http://mes-server:8080/services/CIM_TO_MES_SERVER");
                writer.WriteLine("Timeout=30000");
                writer.WriteLine("RetryCount=3");
                writer.WriteLine("RetryInterval=1000");
                writer.WriteLine("ConnectionCheckInterval=60000");
                
                writer.WriteLine("\n[Logging]");
                writer.WriteLine("LogPath=F:\\Logs");
                writer.WriteLine("LogLevel=Info");
                writer.WriteLine("LogRetentionDays=30");
                
                writer.WriteLine("\n[WSDL]");
                writer.WriteLine("TestWSDLPath=F:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（测试服务器）.wsdl");
                writer.WriteLine("ProductionWSDLPath=F:\\AICodeFiles\\solo_mes_report\\document\\CIM_TO_MES_SERVER_NEW（正式服务器）.wsdl");
                writer.WriteLine("UseProduction=false");
                
                writer.WriteLine("\n[DataProcessing]");
                writer.WriteLine("TestResultPattern=END TEST EndTest PASS");
                writer.WriteLine("ProductModel=BG02 B03后盖");
                writer.WriteLine("TestItem=气密性测试");
                
                writer.WriteLine("\n[Business]");
                writer.WriteLine("PlantNo=5502");
                writer.WriteLine("LineNo=Inel");
                writer.WriteLine("Station=气密测试");
                writer.WriteLine("CreateUser=Operator");
                writer.WriteLine("MachineType=SuperProTest5000");
                writer.WriteLine("MachineNo=");
                writer.WriteLine("WorkTimeFormat=yyyy/MM/dd HH:mm:ss");
                writer.WriteLine("TaskIdPrefix=MES_");
            }
        }

        /// <summary>
        /// 从INI文件中读取字符串值
        /// </summary>
        /// <param name="section">配置节</param>
        /// <param name="key">配置键</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>配置值</returns>
        private string ReadValue(string section, string key, string defaultValue)
        {
            try
            {
                // 使用Windows API读取INI文件
                var buffer = new char[256];
                GetPrivateProfileString(section, key, defaultValue, buffer, buffer.Length, _configPath);
                return new string(buffer).TrimEnd('\0');
            }
            catch (Exception)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// 向INI文件中写入字符串值
        /// </summary>
        /// <param name="section">配置节</param>
        /// <param name="key">配置键</param>
        /// <param name="value">配置值</param>
        private void WriteValue(string section, string key, string value)
        {
            try
            {
                // 使用Windows API写入INI文件
                WritePrivateProfileString(section, key, value, _configPath);
            }
            catch (Exception)
            {
                // 忽略写入失败
            }
        }

        #region FileMonitor配置
        /// <summary>
        /// 获取或设置监控目录路径
        /// </summary>
        public string MonitorPath
        {
            get { return ReadValue("FileMonitor", "MonitorPath", "F:\\Data\\TestResults"); }
            set { WriteValue("FileMonitor", "MonitorPath", value); }
        }

        /// <summary>
        /// 获取或设置临时提取目录路径
        /// </summary>
        public string TempExtractPath
        {
            get { return ReadValue("FileMonitor", "TempExtractPath", "F:\\Data\\Temp"); }
            set { WriteValue("FileMonitor", "TempExtractPath", value); }
        }

        /// <summary>
        /// 获取或设置检查间隔（毫秒）
        /// </summary>
        public int CheckInterval
        {
            get { return int.Parse(ReadValue("FileMonitor", "CheckInterval", "5000")); }
            set { WriteValue("FileMonitor", "CheckInterval", value.ToString()); }
        }

        /// <summary>
        /// 获取或设置最大并发任务数
        /// </summary>
        public int MaxConcurrentTasks
        {
            get { return int.Parse(ReadValue("FileMonitor", "MaxConcurrentTasks", "5")); }
            set { WriteValue("FileMonitor", "MaxConcurrentTasks", value.ToString()); }
        }

        /// <summary>
        /// 获取或设置是否删除已处理文件
        /// </summary>
        public bool DeleteProcessedFiles
        {
            get { return bool.Parse(ReadValue("FileMonitor", "DeleteProcessedFiles", "false")); }
            set { WriteValue("FileMonitor", "DeleteProcessedFiles", value.ToString()); }
        }
        #endregion

        #region MESServer配置
        /// <summary>
        /// 获取或设置MES服务器URL
        /// </summary>
        public string ServerUrl
        {
            get { return ReadValue("MESServer", "ServerUrl", "http://mes-server:8080/services/CIM_TO_MES_SERVER"); }
            set { WriteValue("MESServer", "ServerUrl", value); }
        }

        /// <summary>
        /// 获取或设置请求超时时间（毫秒）
        /// </summary>
        public int Timeout
        {
            get { return int.Parse(ReadValue("MESServer", "Timeout", "30000")); }
            set { WriteValue("MESServer", "Timeout", value.ToString()); }
        }

        /// <summary>
        /// 获取或设置重试次数
        /// </summary>
        public int RetryCount
        {
            get { return int.Parse(ReadValue("MESServer", "RetryCount", "3")); }
            set { WriteValue("MESServer", "RetryCount", value.ToString()); }
        }

        /// <summary>
        /// 获取或设置重试间隔（毫秒）
        /// </summary>
        public int RetryInterval
        {
            get { return int.Parse(ReadValue("MESServer", "RetryInterval", "1000")); }
            set { WriteValue("MESServer", "RetryInterval", value.ToString()); }
        }

        /// <summary>
        /// 获取或设置连接检查间隔（毫秒）
        /// </summary>
        public int ConnectionCheckInterval
        {
            get { return int.Parse(ReadValue("MESServer", "ConnectionCheckInterval", "60000")); }
            set { WriteValue("MESServer", "ConnectionCheckInterval", value.ToString()); }
        }
        #endregion

        #region Logging配置
        /// <summary>
        /// 获取或设置日志路径
        /// </summary>
        public string LogPath
        {
            get { return ReadValue("Logging", "LogPath", "F:\\Logs"); }
            set { WriteValue("Logging", "LogPath", value); }
        }

        /// <summary>
        /// 获取或设置日志级别
        /// </summary>
        public string LogLevel
        {
            get { return ReadValue("Logging", "LogLevel", "Info"); }
            set { WriteValue("Logging", "LogLevel", value); }
        }

        /// <summary>
        /// 获取或设置日志保留天数
        /// </summary>
        public int LogRetentionDays
        {
            get { return int.Parse(ReadValue("Logging", "LogRetentionDays", "30")); }
            set { WriteValue("Logging", "LogRetentionDays", value.ToString()); }
        }
        #endregion
        
        #region WSDL配置
        /// <summary>
        /// 获取或设置测试环境WSDL路径
        /// </summary>
        public string TestWSDLPath
        {
            get { return ReadValue("WSDL", "TestWSDLPath", ""); }
            set { WriteValue("WSDL", "TestWSDLPath", value); }
        }
        
        /// <summary>
        /// 获取或设置生产环境WSDL路径
        /// </summary>
        public string ProductionWSDLPath
        {
            get { return ReadValue("WSDL", "ProductionWSDLPath", ""); }
            set { WriteValue("WSDL", "ProductionWSDLPath", value); }
        }
        
        /// <summary>
        /// 获取或设置是否使用生产环境WSDL
        /// </summary>
        public bool UseProductionWSDL
        {
            get { return bool.Parse(ReadValue("WSDL", "UseProduction", "false")); }
            set { WriteValue("WSDL", "UseProduction", value.ToString()); }
        }
        #endregion

        #region DataProcessing配置
        /// <summary>
        /// 获取或设置测试结果匹配模式（只读，不允许修改）
        /// </summary>
        public string TestResultPattern
        {
            get { return ReadValue("DataProcessing", "TestResultPattern", "END TEST EndTest PASS"); }
            // 只读取，不允许修改
            private set { WriteValue("DataProcessing", "TestResultPattern", value); }
        }
        
        /// <summary>
        /// 获取或设置产品型号
        /// </summary>
        public string ProductModel
        {
            get { return ReadValue("DataProcessing", "ProductModel", "BG02 B03后盖"); }
            set { WriteValue("DataProcessing", "ProductModel", value); }
        }
        
        /// <summary>
        /// 获取或设置测试项目
        /// </summary>
        public string TestItem
        {
            get { return ReadValue("DataProcessing", "TestItem", "气密性测试"); }
            set { WriteValue("DataProcessing", "TestItem", value); }
        }
        #endregion
        
        #region Business配置
        /// <summary>
        /// 获取或设置厂区/工厂代码
        /// </summary>
        public string PlantNo
        {
            get { return ReadValue("Business", "PlantNo", "5502"); }
            set { WriteValue("Business", "PlantNo", value); }
        }
        
        /// <summary>
        /// 获取或设置生产线/线体编号
        /// </summary>
        public string LineNo
        {
            get { return ReadValue("Business", "LineNo", "Inel"); }
            set { WriteValue("Business", "LineNo", value); }
        }
        
        /// <summary>
        /// 获取或设置测试工序名称
        /// </summary>
        public string Station
        {
            get { return ReadValue("Business", "Station", "气密测试"); }
            set { WriteValue("Business", "Station", value); }
        }
        
        /// <summary>
        /// 获取或设置操作员/创建用户标识
        /// </summary>
        public string CreateUser
        {
            get { return ReadValue("Business", "CreateUser", "Operator"); }
            set { WriteValue("Business", "CreateUser", value); }
        }
        
        /// <summary>
        /// 获取或设置设备类型标识
        /// </summary>
        public string MachineType
        {
            get { return ReadValue("Business", "MachineType", "SuperProTest5000"); }
            set { WriteValue("Business", "MachineType", value); }
        }
        
        /// <summary>
        /// 获取或设置设备序列号/编号
        /// </summary>
        public string MachineNo
        {
            get { return ReadValue("Business", "MachineNo", string.Empty); }
            set { WriteValue("Business", "MachineNo", value); }
        }
        
        /// <summary>
        /// 获取或设置时间格式
        /// </summary>
        public string WorkTimeFormat
        {
            get { return ReadValue("Business", "WorkTimeFormat", "yyyy/MM/dd HH:mm:ss"); }
            set { WriteValue("Business", "WorkTimeFormat", value); }
        }
        
        /// <summary>
        /// 获取或设置任务ID前缀
        /// </summary>
        public string TaskIdPrefix
        {
            get { return ReadValue("Business", "TaskIdPrefix", "MES_"); }
            set { WriteValue("Business", "TaskIdPrefix", value); }
        }
        #endregion

        /// <summary>
        /// 保存配置到文件
        /// </summary>
        public void Save()
        {
            // 创建配置文件备份
            CreateBackup();
            // 使用Windows API写入INI文件，这里不需要额外操作，因为我们已经在属性setter中实时写入了
        }
        
        /// <summary>
        /// 创建配置文件备份
        /// </summary>
        private void CreateBackup()
        {
            if (!File.Exists(_configPath))
            {
                return;
            }
            
            // 生成备份文件名，格式：config.ini.bak.yyyyMMddHHmmss
            var backupPath = $"{_configPath}.bak.{DateTime.Now:yyyyMMddHHmmss}";
            
            // 复制配置文件到备份文件，允许覆盖已存在的文件
            File.Copy(_configPath, backupPath, true);
        }

        #region Windows API导入
        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int GetPrivateProfileString(
            string lpAppName,
            string lpKeyName,
            string lpDefault,
            char[] lpReturnedString,
            int nSize,
            string lpFileName);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern bool WritePrivateProfileString(
            string lpAppName,
            string lpKeyName,
            string lpString,
            string lpFileName);
        #endregion
    }
}
