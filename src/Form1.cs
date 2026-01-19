using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using solo_mes_report.Config;
using solo_mes_report.DataParser;
using solo_mes_report.FileMonitor;
using solo_mes_report.Logging;
using solo_mes_report.MesCommunication;

namespace solo_mes_report
{
    /// <summary>
    /// MES数据采集上报系统主界面
    /// </summary>
    public partial class Form1 : Form
    {
        // 配置管理器
        private ConfigManager? _configManager;
        // 日志管理器
        private LogManager? _logManager;
        // 数据解析器
        private DataParserService? _dataParser;
        // MES客户端
        private IMesClient? _mesClient;
        // 文件监控器
        private FileMonitorService? _fileMonitor;
        // 是否正在监控
        private bool _isMonitoring;
        // 日志列表
        private BindingList<LogItem> _logItems;
        
        /// <summary>
        /// 日志条目类
        /// </summary>
        private class LogItem
        {
            public string? Time { get; set; }
            public string? Level { get; set; }
            public string? Message { get; set; }
        }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            
            // 初始化日志列表
            _logItems = new BindingList<LogItem>();
            dgvLog.DataSource = _logItems;
            
            // 配置数据网格视图
            ConfigureDataGridView();
        }
        
        /// <summary>
        /// 配置数据网格视图
        /// </summary>
        private void ConfigureDataGridView()
        {
            // 禁止自动生成列
            dgvLog.AutoGenerateColumns = false;
            
            // 设置列宽
            colTime.Width = 180;
            colLevel.Width = 100;
            
            // 设置列的自动填充
            colMessage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            
            // 设置行高
            dgvLog.RowTemplate.Height = 30;
            
            // 设置字体
            dgvLog.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvLog.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            
            // 启用列自动调整大小
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // 允许用户调整列宽
            dgvLog.AllowUserToResizeColumns = true;
        }
        
        /// <summary>
        /// 表单加载事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // 初始化所有模块
                InitializeModules();
                
                // 启动定时器，用于更新状态
                timer1.Start();
                
                // 添加初始日志
                AddLog("系统", "Info", "MES数据采集上报系统已启动");
            }
            catch (Exception ex)
            {
                AddLog("系统", "Error", $"初始化失败: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 初始化所有模块
        /// </summary>
        private void InitializeModules()
        {
            // 1. 初始化配置管理器，确保使用正确的配置文件路径
            // 使用应用程序当前目录下的config.ini文件
            string configPath = Path.Combine(Application.StartupPath, "config.ini");
            _configManager = new ConfigManager(configPath);
            txtMonitorPath.Text = _configManager.MonitorPath;
            
            // 2. 初始化日志管理器
            // 确保日志目录存在
            if (!Directory.Exists(_configManager.LogPath))
            {
                Directory.CreateDirectory(_configManager.LogPath);
            }
            _logManager = new LogManager(_configManager.LogPath, _configManager.LogLevel);
            
            // 3. 初始化数据解析器
            _dataParser = new DataParserService(_configManager);
            
            // 4. 初始化MES客户端
            _mesClient = new MesClient(
                _configManager.ServerUrl,
                _configManager.Timeout,
                _configManager.ConnectionCheckInterval,
                _configManager.RetryCount,
                _configManager.RetryInterval,
                _configManager.TestWSDLPath,
                _configManager.ProductionWSDLPath,
                _configManager.UseProductionWSDL);
            
            // 注册连接状态变更事件
            _mesClient.ConnectionStatusChanged += MesClient_ConnectionStatusChanged;
            
            // 5. 初始化文件监控器
            _fileMonitor = new FileMonitorService(_configManager, _logManager, _dataParser, _mesClient);
            
            // 6. 启动连接检查
            Task.Run(() => _mesClient.StartConnectionCheckAsync());
        }
        
        /// <summary>
        /// MES客户端连接状态变更事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="isConnected">是否连接成功</param>
        private void MesClient_ConnectionStatusChanged(object? sender, bool isConnected)
        {
            // 在UI线程上更新连接状态
            Invoke(new Action(() =>
            {
                if (isConnected)
                {
                    lblConnectionStatus.Text = "已连接";
                    lblConnectionStatus.ForeColor = System.Drawing.Color.Green;
                    AddLog("连接", "Info", "MES服务器连接成功");
                }
                else
                {
                    lblConnectionStatus.Text = "未连接";
                    lblConnectionStatus.ForeColor = System.Drawing.Color.Red;
                    AddLog("连接", "Warn", "MES服务器连接断开");
                }
            }));
        }
        
        /// <summary>
        /// 定时器事件，用于更新状态
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                // 更新队列数量和处理中数量
                lblQueueCount.Text = _fileMonitor?.QueueCount.ToString() ?? "0";
                lblProcessingCount.Text = _fileMonitor?.CurrentProcessingCount.ToString() ?? "0";
            }
            catch (Exception ex)
            {
                AddLog("系统", "Error", $"更新状态失败: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 添加日志到数据网格视图
        /// </summary>
        /// <param name="source">日志来源</param>
        /// <param name="level">日志级别</param>
        /// <param name="message">日志消息</param>
        private void AddLog(string source, string level, string message)
        {
            // 在UI线程上添加日志
            Invoke(new Action(() =>
            {
                _logItems.Add(new LogItem
                {
                    Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    Level = level,
                    Message = $"{source} | {message}"
                });
                
                // 自动滚动到最后一行
                dgvLog.FirstDisplayedScrollingRowIndex = dgvLog.Rows.Count - 1;
            }));
        }
        
        /// <summary>
        /// 启动/停止监控按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnStartStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isMonitoring)
                {
                    // 停止监控
                    _fileMonitor!.StopMonitoring();
                    _isMonitoring = false;
                    btnStartStop.Text = "启动监控";
                    btnStartStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
                    AddLog("监控", "Info", "文件监控已停止");
                }
                else
                {
                    // 保存监控目录设置
                    _configManager!.MonitorPath = txtMonitorPath.Text;
                    _configManager.Save();
                    
                    // 启动监控
                    _fileMonitor!.StartMonitoring();
                    _isMonitoring = true;
                    btnStartStop.Text = "停止监控";
                    btnStartStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
                    AddLog("监控", "Info", $"文件监控已启动，监控目录: {txtMonitorPath.Text}");
                }
            }
            catch (Exception ex)
            {
                AddLog("监控", "Error", $"操作失败: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 手动添加文件按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnAddFile_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "7z文件|*.7z";
                    openFileDialog.Title = "选择要添加的.7z文件";
                    
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog.FileName;
                        _fileMonitor!.AddFileToQueue(filePath);
                        AddLog("文件", "Info", $"手动添加文件: {filePath}");
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog("文件", "Error", $"添加文件失败: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 配置按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnConfig_Click(object sender, EventArgs e)
        {
            try
            {
                // 打开配置界面
                using (ConfigForm configForm = new ConfigForm(_configManager!))
                {
                    if (configForm.ShowDialog() == DialogResult.OK)
                    {
                        // 配置已保存，更新界面和模块
                        UpdateModulesFromConfig();
                        AddLog("配置", "Info", "配置已更新");
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog("配置", "Error", $"打开配置界面失败: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 从配置更新模块
        /// </summary>
        private void UpdateModulesFromConfig()
        {
            // 更新监控路径显示
            txtMonitorPath.Text = _configManager!.MonitorPath;
            
            // 更新日志管理器配置
            _logManager!.UpdateConfig(_configManager.LogPath, _configManager.LogLevel);
            
            // 更新MES客户端配置
            _mesClient!.UpdateConfig(
                _configManager.ServerUrl,
                _configManager.Timeout,
                _configManager.ConnectionCheckInterval,
                _configManager.RetryCount,
                _configManager.RetryInterval);
            
            // 切换WSDL环境
            _mesClient.SwitchWSDLEnvironment(_configManager.UseProductionWSDL);
            
            // 更新文件监控器配置
            _fileMonitor!.UpdateConfig(_configManager);
        }
        
        /// <summary>
        /// 清空日志按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            try
            {
                _logItems.Clear();
                AddLog("日志", "Info", "日志已清空");
            }
            catch (Exception ex)
            {
                AddLog("日志", "Error", $"清空日志失败: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 表单关闭事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // 停止监控
                if (_isMonitoring)
                {
                    _fileMonitor!.StopMonitoring();
                }
                
                // 停止定时器
                timer1.Stop();
                
                // 释放资源
                _mesClient!.Dispose();
                
                AddLog("系统", "Info", "MES数据采集上报系统已关闭");
            }
            catch (Exception ex)
            {
                AddLog("系统", "Error", $"关闭系统失败: {ex.Message}");
            }
        }
    }
}
