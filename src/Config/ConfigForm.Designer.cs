using System;using System.Drawing;using System.Windows.Forms;namespace solo_mes_report{
    partial class ConfigForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabFileMonitor = new System.Windows.Forms.TabPage();
            this.chkDeleteProcessedFiles = new System.Windows.Forms.CheckBox();
            this.numMaxConcurrentTasks = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.numCheckInterval = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.btnBrowseTempPath = new System.Windows.Forms.Button();
            this.txtTempExtractPath = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBrowseMonitorPath = new System.Windows.Forms.Button();
            this.txtMonitorPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabMESServer = new System.Windows.Forms.TabPage();
            this.numConnectionCheckInterval = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.numRetryInterval = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.numRetryCount = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.txtServerUrl = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTestWSDLPath = new System.Windows.Forms.TextBox();
            this.txtProductionWSDLPath = new System.Windows.Forms.TextBox();
            this.btnBrowseTestWSDL = new System.Windows.Forms.Button();
            this.btnBrowseProductionWSDL = new System.Windows.Forms.Button();
            this.chkUseProductionWSDL = new System.Windows.Forms.CheckBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.tabLogging = new System.Windows.Forms.TabPage();
            this.numLogRetentionDays = new System.Windows.Forms.NumericUpDown();
            this.label17 = new System.Windows.Forms.Label();
            this.txtLogLevel = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.btnBrowseLogPath = new System.Windows.Forms.Button();
            this.txtLogPath = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tabDataProcessing = new System.Windows.Forms.TabPage();
            this.txtTestResultPattern = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtProductModel = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtTestItem = new System.Windows.Forms.TextBox();
            
            // 业务参数选项卡
            this.tabBusiness = new System.Windows.Forms.TabPage();
            this.txtTaskIdPrefix = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.txtWorkTimeFormat = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.txtMachineNo = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.txtMachineType = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtCreateUser = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtStation = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtLineNo = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtPlantNo = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabFileMonitor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxConcurrentTasks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheckInterval)).BeginInit();
            this.tabMESServer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConnectionCheckInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            this.tabLogging.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLogRetentionDays)).BeginInit();
            this.tabDataProcessing.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabFileMonitor);
            this.tabControl1.Controls.Add(this.tabMESServer);
            this.tabControl1.Controls.Add(this.tabBusiness);
            this.tabControl1.Controls.Add(this.tabLogging);
            this.tabControl1.Controls.Add(this.tabDataProcessing);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(600, 300);
            this.tabControl1.TabIndex = 0;
            // 
            // tabFileMonitor
            // 
            this.tabFileMonitor.Controls.Add(this.chkDeleteProcessedFiles);
            this.tabFileMonitor.Controls.Add(this.numMaxConcurrentTasks);
            this.tabFileMonitor.Controls.Add(this.label5);
            this.tabFileMonitor.Controls.Add(this.numCheckInterval);
            this.tabFileMonitor.Controls.Add(this.label4);
            this.tabFileMonitor.Controls.Add(this.btnBrowseTempPath);
            this.tabFileMonitor.Controls.Add(this.txtTempExtractPath);
            this.tabFileMonitor.Controls.Add(this.label3);
            this.tabFileMonitor.Controls.Add(this.btnBrowseMonitorPath);
            this.tabFileMonitor.Controls.Add(this.txtMonitorPath);
            this.tabFileMonitor.Controls.Add(this.label2);
            this.tabFileMonitor.Location = new System.Drawing.Point(4, 29);
            this.tabFileMonitor.Name = "tabFileMonitor";
            this.tabFileMonitor.Padding = new System.Windows.Forms.Padding(3);
            this.tabFileMonitor.Size = new System.Drawing.Size(592, 267);
            this.tabFileMonitor.TabIndex = 0;
            this.tabFileMonitor.Text = "文件监控";
            this.tabFileMonitor.UseVisualStyleBackColor = true;
            // 
            // chkDeleteProcessedFiles
            // 
            this.chkDeleteProcessedFiles.AutoSize = true;
            this.chkDeleteProcessedFiles.Location = new System.Drawing.Point(120, 200);
            this.chkDeleteProcessedFiles.Name = "chkDeleteProcessedFiles";
            this.chkDeleteProcessedFiles.Size = new System.Drawing.Size(150, 20);
            this.chkDeleteProcessedFiles.TabIndex = 10;
            this.chkDeleteProcessedFiles.Text = "删除已处理的文件";
            this.chkDeleteProcessedFiles.UseVisualStyleBackColor = true;
            // 
            // numMaxConcurrentTasks
            // 
            this.numMaxConcurrentTasks.Location = new System.Drawing.Point(120, 160);
            this.numMaxConcurrentTasks.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numMaxConcurrentTasks.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxConcurrentTasks.Name = "numMaxConcurrentTasks";
            this.numMaxConcurrentTasks.Size = new System.Drawing.Size(150, 27);
            this.numMaxConcurrentTasks.TabIndex = 9;
            this.numMaxConcurrentTasks.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "最大并发数：";
            // 
            // numCheckInterval
            // 
            this.numCheckInterval.Location = new System.Drawing.Point(120, 120);
            this.numCheckInterval.Maximum = new decimal(new int[] { 300000, 0, 0, 0 });
            this.numCheckInterval.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numCheckInterval.Name = "numCheckInterval";
            this.numCheckInterval.Size = new System.Drawing.Size(150, 27);
            this.numCheckInterval.TabIndex = 7;
            this.numCheckInterval.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "检查间隔：";
            // 
            // btnBrowseTempPath
            // 
            this.btnBrowseTempPath.Location = new System.Drawing.Point(480, 80);
            this.btnBrowseTempPath.Name = "btnBrowseTempPath";
            this.btnBrowseTempPath.Size = new System.Drawing.Size(80, 30);
            this.btnBrowseTempPath.TabIndex = 5;
            this.btnBrowseTempPath.Text = "浏览...";
            this.btnBrowseTempPath.UseVisualStyleBackColor = true;
            this.btnBrowseTempPath.Click += new System.EventHandler(this.btnBrowseTempPath_Click);
            // 
            // txtTempExtractPath
            // 
            this.txtTempExtractPath.Location = new System.Drawing.Point(120, 80);
            this.txtTempExtractPath.Name = "txtTempExtractPath";
            this.txtTempExtractPath.Size = new System.Drawing.Size(350, 27);
            this.txtTempExtractPath.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "临时提取目录：";
            // 
            // btnBrowseMonitorPath
            // 
            this.btnBrowseMonitorPath.Location = new System.Drawing.Point(480, 40);
            this.btnBrowseMonitorPath.Name = "btnBrowseMonitorPath";
            this.btnBrowseMonitorPath.Size = new System.Drawing.Size(80, 30);
            this.btnBrowseMonitorPath.TabIndex = 2;
            this.btnBrowseMonitorPath.Text = "浏览...";
            this.btnBrowseMonitorPath.UseVisualStyleBackColor = true;
            this.btnBrowseMonitorPath.Click += new System.EventHandler(this.btnBrowseMonitorPath_Click);
            // 
            // txtMonitorPath
            // 
            this.txtMonitorPath.Location = new System.Drawing.Point(120, 40);
            this.txtMonitorPath.Name = "txtMonitorPath";
            this.txtMonitorPath.Size = new System.Drawing.Size(350, 27);
            this.txtMonitorPath.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "监控目录：";
            // 
            // tabMESServer
            // 
            // 创建新的标签用于WSDL配置
            System.Windows.Forms.Label labelTestWSDL = new System.Windows.Forms.Label();
            labelTestWSDL.AutoSize = true;
            labelTestWSDL.Location = new System.Drawing.Point(20, 160);
            labelTestWSDL.Name = "labelTestWSDL";
            labelTestWSDL.Size = new System.Drawing.Size(94, 20);
            labelTestWSDL.TabIndex = 16;
            labelTestWSDL.Text = "测试WSDL路径：";
            
            System.Windows.Forms.Label labelProductionWSDL = new System.Windows.Forms.Label();
            labelProductionWSDL.AutoSize = true;
            labelProductionWSDL.Location = new System.Drawing.Point(20, 200);
            labelProductionWSDL.Name = "labelProductionWSDL";
            labelProductionWSDL.Size = new System.Drawing.Size(94, 20);
            labelProductionWSDL.TabIndex = 17;
            labelProductionWSDL.Text = "生产WSDL路径：";
            
            // 添加WSDL相关控件到MES服务器选项卡
            this.tabMESServer.Controls.Add(this.chkUseProductionWSDL);
            this.tabMESServer.Controls.Add(this.btnBrowseProductionWSDL);
            this.tabMESServer.Controls.Add(this.txtProductionWSDLPath);
            this.tabMESServer.Controls.Add(labelProductionWSDL);
            this.tabMESServer.Controls.Add(this.btnBrowseTestWSDL);
            this.tabMESServer.Controls.Add(this.txtTestWSDLPath);
            this.tabMESServer.Controls.Add(labelTestWSDL);
            this.tabMESServer.Controls.Add(this.numConnectionCheckInterval);
            this.tabMESServer.Controls.Add(this.label13);
            this.tabMESServer.Controls.Add(this.numRetryInterval);
            this.tabMESServer.Controls.Add(this.label12);
            this.tabMESServer.Controls.Add(this.numRetryCount);
            this.tabMESServer.Controls.Add(this.label11);
            this.tabMESServer.Controls.Add(this.numTimeout);
            this.tabMESServer.Controls.Add(this.label10);
            this.tabMESServer.Controls.Add(this.txtServerUrl);
            this.tabMESServer.Controls.Add(this.label9);
            this.tabMESServer.Location = new System.Drawing.Point(4, 29);
            this.tabMESServer.Name = "tabMESServer";
            this.tabMESServer.Padding = new System.Windows.Forms.Padding(3);
            this.tabMESServer.Size = new System.Drawing.Size(592, 267);
            this.tabMESServer.TabIndex = 1;
            this.tabMESServer.Text = "MES服务器";
            this.tabMESServer.UseVisualStyleBackColor = true;
            // 
            // chkUseProductionWSDL
            // 
            this.chkUseProductionWSDL.AutoSize = true;
            this.chkUseProductionWSDL.Location = new System.Drawing.Point(120, 240);
            this.chkUseProductionWSDL.Name = "chkUseProductionWSDL";
            this.chkUseProductionWSDL.Size = new System.Drawing.Size(142, 20);
            this.chkUseProductionWSDL.TabIndex = 15;
            this.chkUseProductionWSDL.Text = "使用生产环境WSDL";
            this.chkUseProductionWSDL.UseVisualStyleBackColor = true;
            // 
            // btnBrowseProductionWSDL
            // 
            this.btnBrowseProductionWSDL.Location = new System.Drawing.Point(480, 200);
            this.btnBrowseProductionWSDL.Name = "btnBrowseProductionWSDL";
            this.btnBrowseProductionWSDL.Size = new System.Drawing.Size(80, 30);
            this.btnBrowseProductionWSDL.TabIndex = 14;
            this.btnBrowseProductionWSDL.Text = "浏览...";
            this.btnBrowseProductionWSDL.UseVisualStyleBackColor = true;
            this.btnBrowseProductionWSDL.Click += new System.EventHandler(this.btnBrowseProductionWSDL_Click);
            // 
            // txtProductionWSDLPath
            // 
            this.txtProductionWSDLPath.Location = new System.Drawing.Point(120, 200);
            this.txtProductionWSDLPath.Name = "txtProductionWSDLPath";
            this.txtProductionWSDLPath.Size = new System.Drawing.Size(350, 27);
            this.txtProductionWSDLPath.TabIndex = 13;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(20, 200);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(94, 20);
            this.label16.TabIndex = 12;
            this.label16.Text = "生产WSDL路径：";
            // 
            // btnBrowseTestWSDL
            // 
            this.btnBrowseTestWSDL.Location = new System.Drawing.Point(480, 160);
            this.btnBrowseTestWSDL.Name = "btnBrowseTestWSDL";
            this.btnBrowseTestWSDL.Size = new System.Drawing.Size(80, 30);
            this.btnBrowseTestWSDL.TabIndex = 11;
            this.btnBrowseTestWSDL.Text = "浏览...";
            this.btnBrowseTestWSDL.UseVisualStyleBackColor = true;
            this.btnBrowseTestWSDL.Click += new System.EventHandler(this.btnBrowseTestWSDL_Click);
            // 
            // txtTestWSDLPath
            // 
            this.txtTestWSDLPath.Location = new System.Drawing.Point(120, 160);
            this.txtTestWSDLPath.Name = "txtTestWSDLPath";
            this.txtTestWSDLPath.Size = new System.Drawing.Size(350, 27);
            this.txtTestWSDLPath.TabIndex = 10;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(20, 160);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(82, 20);
            this.label15.TabIndex = 9;
            this.label15.Text = "测试WSDL路径：";
            // 
            // numConnectionCheckInterval
            // 
            this.numConnectionCheckInterval.Location = new System.Drawing.Point(120, 120);
            this.numConnectionCheckInterval.Maximum = new decimal(new int[] { 300000, 0, 0, 0 });
            this.numConnectionCheckInterval.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numConnectionCheckInterval.Name = "numConnectionCheckInterval";
            this.numConnectionCheckInterval.Size = new System.Drawing.Size(150, 27);
            this.numConnectionCheckInterval.TabIndex = 8;
            this.numConnectionCheckInterval.Value = new decimal(new int[] { 60000, 0, 0, 0 });
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(20, 120);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(94, 20);
            this.label13.TabIndex = 7;
            this.label13.Text = "连接检查间隔：";
            // 
            // numRetryInterval
            // 
            this.numRetryInterval.Location = new System.Drawing.Point(120, 80);
            this.numRetryInterval.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            this.numRetryInterval.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numRetryInterval.Name = "numRetryInterval";
            this.numRetryInterval.Size = new System.Drawing.Size(150, 27);
            this.numRetryInterval.TabIndex = 6;
            this.numRetryInterval.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 80);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(82, 20);
            this.label12.TabIndex = 5;
            this.label12.Text = "重试间隔：";
            // 
            // numRetryCount
            // 
            this.numRetryCount.Location = new System.Drawing.Point(120, 40);
            this.numRetryCount.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numRetryCount.Name = "numRetryCount";
            this.numRetryCount.Size = new System.Drawing.Size(150, 27);
            this.numRetryCount.TabIndex = 4;
            this.numRetryCount.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(20, 40);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(66, 20);
            this.label11.TabIndex = 3;
            this.label11.Text = "重试次数：";
            // 
            // numTimeout
            // 
            this.numTimeout.Location = new System.Drawing.Point(400, 40);
            this.numTimeout.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            this.numTimeout.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(150, 27);
            this.numTimeout.TabIndex = 2;
            this.numTimeout.Value = new decimal(new int[] { 30000, 0, 0, 0 });
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(310, 40);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 20);
            this.label10.TabIndex = 1;
            this.label10.Text = "超时时间：";
            // 
            // txtServerUrl
            // 
            this.txtServerUrl.Location = new System.Drawing.Point(120, 0);
            this.txtServerUrl.Name = "txtServerUrl";
            this.txtServerUrl.Size = new System.Drawing.Size(440, 27);
            this.txtServerUrl.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(20, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "服务器URL：";
            // 
            // tabLogging
            // 
            this.tabLogging.Controls.Add(this.numLogRetentionDays);
            this.tabLogging.Controls.Add(this.label17);
            this.tabLogging.Controls.Add(this.txtLogLevel);
            this.tabLogging.Controls.Add(this.label16);
            this.tabLogging.Controls.Add(this.btnBrowseLogPath);
            this.tabLogging.Controls.Add(this.txtLogPath);
            this.tabLogging.Controls.Add(this.label15);
            this.tabLogging.Location = new System.Drawing.Point(4, 29);
            this.tabLogging.Name = "tabLogging";
            this.tabLogging.Padding = new System.Windows.Forms.Padding(3);
            this.tabLogging.Size = new System.Drawing.Size(592, 267);
            this.tabLogging.TabIndex = 2;
            this.tabLogging.Text = "日志配置";
            this.tabLogging.UseVisualStyleBackColor = true;
            // 
            // numLogRetentionDays
            // 
            this.numLogRetentionDays.Location = new System.Drawing.Point(120, 120);
            this.numLogRetentionDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numLogRetentionDays.Name = "numLogRetentionDays";
            this.numLogRetentionDays.Size = new System.Drawing.Size(150, 27);
            this.numLogRetentionDays.TabIndex = 6;
            this.numLogRetentionDays.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(20, 120);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(94, 20);
            this.label17.TabIndex = 5;
            this.label17.Text = "日志保留天数：";
            // 
            // txtLogLevel
            // 
            this.txtLogLevel.Location = new System.Drawing.Point(120, 80);
            this.txtLogLevel.Name = "txtLogLevel";
            this.txtLogLevel.Size = new System.Drawing.Size(150, 27);
            this.txtLogLevel.TabIndex = 4;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(20, 80);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(66, 20);
            this.label16.TabIndex = 3;
            this.label16.Text = "日志级别：";
            // 
            // btnBrowseLogPath
            // 
            this.btnBrowseLogPath.Location = new System.Drawing.Point(480, 40);
            this.btnBrowseLogPath.Name = "btnBrowseLogPath";
            this.btnBrowseLogPath.Size = new System.Drawing.Size(80, 30);
            this.btnBrowseLogPath.TabIndex = 2;
            this.btnBrowseLogPath.Text = "浏览...";
            this.btnBrowseLogPath.UseVisualStyleBackColor = true;
            this.btnBrowseLogPath.Click += new System.EventHandler(this.btnBrowseLogPath_Click);
            // 
            // txtLogPath
            // 
            this.txtLogPath.Location = new System.Drawing.Point(120, 40);
            this.txtLogPath.Name = "txtLogPath";
            this.txtLogPath.Size = new System.Drawing.Size(350, 27);
            this.txtLogPath.TabIndex = 1;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(20, 40);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(82, 20);
            this.label15.TabIndex = 0;
            this.label15.Text = "日志路径：";
            // 
        // 
        // tabBusiness
        // 
        this.tabBusiness.Controls.Add(this.txtTaskIdPrefix);
        this.tabBusiness.Controls.Add(this.label29);
        this.tabBusiness.Controls.Add(this.txtWorkTimeFormat);
        this.tabBusiness.Controls.Add(this.label28);
        this.tabBusiness.Controls.Add(this.txtMachineNo);
        this.tabBusiness.Controls.Add(this.label27);
        this.tabBusiness.Controls.Add(this.txtMachineType);
        this.tabBusiness.Controls.Add(this.label26);
        this.tabBusiness.Controls.Add(this.txtCreateUser);
        this.tabBusiness.Controls.Add(this.label25);
        this.tabBusiness.Controls.Add(this.txtStation);
        this.tabBusiness.Controls.Add(this.label24);
        this.tabBusiness.Controls.Add(this.txtLineNo);
        this.tabBusiness.Controls.Add(this.label23);
        this.tabBusiness.Controls.Add(this.txtPlantNo);
        this.tabBusiness.Controls.Add(this.label22);
        this.tabBusiness.AutoScroll = true;
        this.tabBusiness.Location = new System.Drawing.Point(4, 29);
        this.tabBusiness.Name = "tabBusiness";
        this.tabBusiness.Padding = new System.Windows.Forms.Padding(3);
        this.tabBusiness.Size = new System.Drawing.Size(592, 267);
        this.tabBusiness.TabIndex = 2;
        this.tabBusiness.Text = "业务参数";
        this.tabBusiness.UseVisualStyleBackColor = true;
        // 
        // txtPlantNo
        // 
        this.txtPlantNo.Location = new System.Drawing.Point(120, 40);
        this.txtPlantNo.Name = "txtPlantNo";
        this.txtPlantNo.Size = new System.Drawing.Size(440, 27);
        this.txtPlantNo.TabIndex = 1;
        // 
        // label22
        // 
        this.label22.AutoSize = true;
        this.label22.Location = new System.Drawing.Point(20, 40);
        this.label22.Name = "label22";
        this.label22.Size = new System.Drawing.Size(78, 20);
        this.label22.TabIndex = 0;
        this.label22.Text = "工厂编号：";
        // 
        // txtLineNo
        // 
        this.txtLineNo.Location = new System.Drawing.Point(120, 80);
        this.txtLineNo.Name = "txtLineNo";
        this.txtLineNo.Size = new System.Drawing.Size(440, 27);
        this.txtLineNo.TabIndex = 3;
        // 
        // label23
        // 
        this.label23.AutoSize = true;
        this.label23.Location = new System.Drawing.Point(20, 80);
        this.label23.Name = "label23";
        this.label23.Size = new System.Drawing.Size(78, 20);
        this.label23.TabIndex = 2;
        this.label23.Text = "生产线号：";
        // 
        // txtStation
        // 
        this.txtStation.Location = new System.Drawing.Point(120, 120);
        this.txtStation.Name = "txtStation";
        this.txtStation.Size = new System.Drawing.Size(440, 27);
        this.txtStation.TabIndex = 5;
        // 
        // label24
        // 
        this.label24.AutoSize = true;
        this.label24.Location = new System.Drawing.Point(20, 120);
        this.label24.Name = "label24";
        this.label24.Size = new System.Drawing.Size(78, 20);
        this.label24.TabIndex = 4;
        this.label24.Text = "工位编号：";
        // 
        // txtCreateUser
        // 
        this.txtCreateUser.Location = new System.Drawing.Point(120, 160);
        this.txtCreateUser.Name = "txtCreateUser";
        this.txtCreateUser.Size = new System.Drawing.Size(440, 27);
        this.txtCreateUser.TabIndex = 7;
        // 
        // label25
        // 
        this.label25.AutoSize = true;
        this.label25.Location = new System.Drawing.Point(20, 160);
        this.label25.Name = "label25";
        this.label25.Size = new System.Drawing.Size(78, 20);
        this.label25.TabIndex = 6;
        this.label25.Text = "创建用户：";
        // 
        // txtMachineType
        // 
        this.txtMachineType.Location = new System.Drawing.Point(120, 200);
        this.txtMachineType.Name = "txtMachineType";
        this.txtMachineType.Size = new System.Drawing.Size(440, 27);
        this.txtMachineType.TabIndex = 9;
        // 
        // label26
        // 
        this.label26.AutoSize = true;
        this.label26.Location = new System.Drawing.Point(20, 200);
        this.label26.Name = "label26";
        this.label26.Size = new System.Drawing.Size(78, 20);
        this.label26.TabIndex = 8;
        this.label26.Text = "设备类型：";
        // 
        // txtMachineNo
        // 
        this.txtMachineNo.Location = new System.Drawing.Point(120, 240);
        this.txtMachineNo.Name = "txtMachineNo";
        this.txtMachineNo.Size = new System.Drawing.Size(440, 27);
        this.txtMachineNo.TabIndex = 11;
        // 
        // label27
        // 
        this.label27.AutoSize = true;
        this.label27.Location = new System.Drawing.Point(20, 240);
        this.label27.Name = "label27";
        this.label27.Size = new System.Drawing.Size(78, 20);
        this.label27.TabIndex = 10;
        this.label27.Text = "设备编号：";
        // 
        // txtWorkTimeFormat
        // 
        this.txtWorkTimeFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.txtWorkTimeFormat.FormattingEnabled = true;
        this.txtWorkTimeFormat.Items.AddRange(new object[] {
        "yyyy-MM-dd HH:mm:ss",
        "yyyy/MM/dd HH:mm:ss",
        "yyyyMMddHHmmss",
        "yyyy-MM-dd"});
        this.txtWorkTimeFormat.Location = new System.Drawing.Point(120, 280);
        this.txtWorkTimeFormat.Name = "txtWorkTimeFormat";
        this.txtWorkTimeFormat.Size = new System.Drawing.Size(440, 28);
        this.txtWorkTimeFormat.TabIndex = 13;
        // 
        // label28
        // 
        this.label28.AutoSize = true;
        this.label28.Location = new System.Drawing.Point(20, 280);
        this.label28.Name = "label28";
        this.label28.Size = new System.Drawing.Size(94, 20);
        this.label28.TabIndex = 12;
        this.label28.Text = "工作时间格式：";
        // 
        // txtTaskIdPrefix
        // 
        this.txtTaskIdPrefix.Location = new System.Drawing.Point(120, 320);
        this.txtTaskIdPrefix.Name = "txtTaskIdPrefix";
        this.txtTaskIdPrefix.Size = new System.Drawing.Size(440, 27);
        this.txtTaskIdPrefix.TabIndex = 15;
        // 
        // label29
        // 
        this.label29.AutoSize = true;
        this.label29.Location = new System.Drawing.Point(20, 320);
        this.label29.Name = "label29";
        this.label29.Size = new System.Drawing.Size(82, 20);
        this.label29.TabIndex = 14;
        this.label29.Text = "任务ID前缀：";
        // 
        // tabDataProcessing
        // 
        this.tabDataProcessing.Controls.Add(this.txtTestItem);
        this.tabDataProcessing.Controls.Add(this.label21);
        this.tabDataProcessing.Controls.Add(this.txtProductModel);
        this.tabDataProcessing.Controls.Add(this.label20);
        this.tabDataProcessing.Controls.Add(this.txtTestResultPattern);
        this.tabDataProcessing.Controls.Add(this.label19);
        this.tabDataProcessing.Location = new System.Drawing.Point(4, 29);
        this.tabDataProcessing.Name = "tabDataProcessing";
        this.tabDataProcessing.Padding = new System.Windows.Forms.Padding(3);
        this.tabDataProcessing.Size = new System.Drawing.Size(592, 267);
        this.tabDataProcessing.TabIndex = 3;
        this.tabDataProcessing.Text = "数据处理";
        this.tabDataProcessing.UseVisualStyleBackColor = true;
        // 
        // txtTestItem
        // 
        this.txtTestItem.Location = new System.Drawing.Point(120, 120);
        this.txtTestItem.Name = "txtTestItem";
        this.txtTestItem.Size = new System.Drawing.Size(440, 27);
        this.txtTestItem.TabIndex = 5;
        // 
        // label21
        // 
        this.label21.AutoSize = true;
        this.label21.Location = new System.Drawing.Point(20, 120);
        this.label21.Name = "label21";
        this.label21.Size = new System.Drawing.Size(78, 20);
        this.label21.TabIndex = 4;
        this.label21.Text = "测试项目：";
        // 
        // txtProductModel
        // 
        this.txtProductModel.Location = new System.Drawing.Point(120, 80);
        this.txtProductModel.Name = "txtProductModel";
        this.txtProductModel.Size = new System.Drawing.Size(440, 27);
        this.txtProductModel.TabIndex = 3;
        // 
        // label20
        // 
        this.label20.AutoSize = true;
        this.label20.Location = new System.Drawing.Point(20, 80);
        this.label20.Name = "label20";
        this.label20.Size = new System.Drawing.Size(78, 20);
        this.label20.TabIndex = 2;
        this.label20.Text = "产品型号：";
        // 
        // txtTestResultPattern
        // 
        this.txtTestResultPattern.Enabled = false;
        this.txtTestResultPattern.Location = new System.Drawing.Point(120, 40);
        this.txtTestResultPattern.Name = "txtTestResultPattern";
        this.txtTestResultPattern.Size = new System.Drawing.Size(440, 27);
        this.txtTestResultPattern.TabIndex = 1;
        // 
        // label19
        // 
        this.label19.AutoSize = true;
        this.label19.Location = new System.Drawing.Point(20, 40);
        this.label19.Name = "label19";
        this.label19.Size = new System.Drawing.Size(94, 20);
        this.label19.TabIndex = 0;
        this.label19.Text = "测试结果模式：";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(350, 330);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(470, 330);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 390);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "系统配置";
            this.tabControl1.ResumeLayout(false);
            this.tabFileMonitor.ResumeLayout(false);
            this.tabFileMonitor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxConcurrentTasks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheckInterval)).EndInit();
            this.tabMESServer.ResumeLayout(false);
            this.tabMESServer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConnectionCheckInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRetryCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            this.tabLogging.ResumeLayout(false);
            this.tabLogging.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLogRetentionDays)).EndInit();
            this.tabDataProcessing.ResumeLayout(false);
            this.tabDataProcessing.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabFileMonitor;
        private System.Windows.Forms.TabPage tabMESServer;
        private System.Windows.Forms.TabPage tabLogging;
        private System.Windows.Forms.TabPage tabDataProcessing;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox chkDeleteProcessedFiles;
        private System.Windows.Forms.NumericUpDown numMaxConcurrentTasks;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numCheckInterval;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnBrowseTempPath;
        private System.Windows.Forms.TextBox txtTempExtractPath;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBrowseMonitorPath;
        private System.Windows.Forms.TextBox txtMonitorPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numConnectionCheckInterval;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numRetryInterval;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numRetryCount;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtServerUrl;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numLogRetentionDays;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtLogLevel;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btnBrowseLogPath;
        private System.Windows.Forms.TextBox txtLogPath;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTestWSDLPath;
        private System.Windows.Forms.TextBox txtProductionWSDLPath;
        private System.Windows.Forms.Button btnBrowseTestWSDL;
        private System.Windows.Forms.Button btnBrowseProductionWSDL;
        private System.Windows.Forms.CheckBox chkUseProductionWSDL;
        private System.Windows.Forms.TextBox txtTestResultPattern;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtProductModel;
        private System.Windows.Forms.TextBox txtTestItem;
        private System.Windows.Forms.TabPage tabBusiness;
        private System.Windows.Forms.TextBox txtPlantNo;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtLineNo;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtStation;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtCreateUser;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtMachineType;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtMachineNo;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox txtWorkTimeFormat;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox txtTaskIdPrefix;
        private System.Windows.Forms.Label label29;
    }
}