using System;
using System.Windows.Forms;
using solo_mes_report.Config;

namespace solo_mes_report
{
    /// <summary>
    /// 配置管理表单
    /// </summary>
    public partial class ConfigForm : Form
    {
        // 配置管理器实例
        private readonly ConfigManager _configManager;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="configManager">配置管理器实例</param>
        public ConfigForm(ConfigManager configManager)
        {
            InitializeComponent();
            _configManager = configManager;
            // 从配置加载数据到界面
            LoadConfigToUI();
        }
        
        /// <summary>
        /// 从配置加载数据到界面
        /// </summary>
        private void LoadConfigToUI()
        {
            // FileMonitor配置
            txtMonitorPath.Text = _configManager.MonitorPath;
            txtTempExtractPath.Text = _configManager.TempExtractPath;
            numCheckInterval.Value = _configManager.CheckInterval;
            numMaxConcurrentTasks.Value = _configManager.MaxConcurrentTasks;
            chkDeleteProcessedFiles.Checked = _configManager.DeleteProcessedFiles;
            
            // MESServer配置
            txtServerUrl.Text = _configManager.ServerUrl;
            numTimeout.Value = _configManager.Timeout;
            numRetryCount.Value = _configManager.RetryCount;
            numRetryInterval.Value = _configManager.RetryInterval;
            numConnectionCheckInterval.Value = _configManager.ConnectionCheckInterval;
            
            // WSDL配置
            txtTestWSDLPath.Text = _configManager.TestWSDLPath;
            txtProductionWSDLPath.Text = _configManager.ProductionWSDLPath;
            chkUseProductionWSDL.Checked = _configManager.UseProductionWSDL;
            
            // Logging配置
            txtLogPath.Text = _configManager.LogPath;
            txtLogLevel.Text = _configManager.LogLevel;
            numLogRetentionDays.Value = _configManager.LogRetentionDays;
            
            // DataProcessing配置
            txtTestResultPattern.Text = _configManager.TestResultPattern;
            txtProductModel.Text = _configManager.ProductModel;
            txtTestItem.Text = _configManager.TestItem;
            
            // Business配置
            txtPlantNo.Text = _configManager.PlantNo;
            txtLineNo.Text = _configManager.LineNo;
            txtStation.Text = _configManager.Station;
            txtCreateUser.Text = _configManager.CreateUser;
            txtMachineType.Text = _configManager.MachineType;
            txtMachineNo.Text = _configManager.MachineNo;
            txtTaskIdPrefix.Text = _configManager.TaskIdPrefix;
            
            // 设置工作时间格式下拉框
            int workTimeFormatIndex = txtWorkTimeFormat.FindStringExact(_configManager.WorkTimeFormat);
            if (workTimeFormatIndex >= 0)
            {
                txtWorkTimeFormat.SelectedIndex = workTimeFormatIndex;
            }
            else
            {
                txtWorkTimeFormat.Text = _configManager.WorkTimeFormat;
            }
        }
        
        /// <summary>
        /// 将界面数据保存到配置
        /// </summary>
        private void SaveConfigFromUI()
        {
            // FileMonitor配置
            _configManager.MonitorPath = txtMonitorPath.Text;
            _configManager.TempExtractPath = txtTempExtractPath.Text;
            _configManager.CheckInterval = (int)numCheckInterval.Value;
            _configManager.MaxConcurrentTasks = (int)numMaxConcurrentTasks.Value;
            _configManager.DeleteProcessedFiles = chkDeleteProcessedFiles.Checked;
            
            // MESServer配置
            _configManager.ServerUrl = txtServerUrl.Text;
            _configManager.Timeout = (int)numTimeout.Value;
            _configManager.RetryCount = (int)numRetryCount.Value;
            _configManager.RetryInterval = (int)numRetryInterval.Value;
            _configManager.ConnectionCheckInterval = (int)numConnectionCheckInterval.Value;
            
            // WSDL配置
            _configManager.TestWSDLPath = txtTestWSDLPath.Text;
            _configManager.ProductionWSDLPath = txtProductionWSDLPath.Text;
            _configManager.UseProductionWSDL = chkUseProductionWSDL.Checked;
            
            // Logging配置
            _configManager.LogPath = txtLogPath.Text;
            _configManager.LogLevel = txtLogLevel.Text;
            _configManager.LogRetentionDays = (int)numLogRetentionDays.Value;
            
            // DataProcessing配置
            // 注意：TestResultPattern现在是只读的，不需要保存
            _configManager.ProductModel = txtProductModel.Text;
            _configManager.TestItem = txtTestItem.Text;
            
            // Business配置
            _configManager.PlantNo = txtPlantNo.Text;
            _configManager.LineNo = txtLineNo.Text;
            _configManager.Station = txtStation.Text;
            _configManager.CreateUser = txtCreateUser.Text;
            _configManager.MachineType = txtMachineType.Text;
            _configManager.MachineNo = txtMachineNo.Text;
            _configManager.WorkTimeFormat = txtWorkTimeFormat.Text;
            _configManager.TaskIdPrefix = txtTaskIdPrefix.Text;
            
            // 保存配置到文件
            _configManager.Save();
        }
        
        /// <summary>
        /// 保存按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 保存配置
                SaveConfigFromUI();
                // 显示保存成功消息
                MessageBox.Show("配置保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 关闭表单
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存配置失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        /// <summary>
        /// 取消按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // 关闭表单，不保存更改
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        
        /// <summary>
        /// 浏览按钮点击事件 - 监控目录
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnBrowseMonitorPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtMonitorPath.Text = dialog.SelectedPath;
                }
            }
        }
        
        /// <summary>
        /// 浏览按钮点击事件 - 临时提取目录
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnBrowseTempPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtTempExtractPath.Text = dialog.SelectedPath;
                }
            }
        }
        
        /// <summary>
        /// 浏览按钮点击事件 - 日志路径
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnBrowseLogPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtLogPath.Text = dialog.SelectedPath;
                }
            }
        }
        
        /// <summary>
        /// 浏览按钮点击事件 - 测试WSDL路径
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnBrowseTestWSDL_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "WSDL文件 (*.wsdl)|*.wsdl|所有文件 (*.*)|*.*";
                dialog.Title = "选择测试WSDL文件";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtTestWSDLPath.Text = dialog.FileName;
                }
            }
        }
        
        /// <summary>
        /// 浏览按钮点击事件 - 生产WSDL路径
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnBrowseProductionWSDL_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "WSDL文件 (*.wsdl)|*.wsdl|所有文件 (*.*)|*.*";
                dialog.Title = "选择生产WSDL文件";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtProductionWSDLPath.Text = dialog.FileName;
                }
            }
        }
    }
}
