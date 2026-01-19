namespace solo_mes_report
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblConnectionStatus = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            lblQueueCount = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            lblProcessingCount = new ToolStripStatusLabel();
            panel1 = new Panel();
            btnStartStop = new Button();
            btnAddFile = new Button();
            btnConfig = new Button();
            txtMonitorPath = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnClearLog = new Button();
            dgvLog = new DataGridView();
            colTime = new DataGridViewTextBoxColumn();
            colLevel = new DataGridViewTextBoxColumn();
            colMessage = new DataGridViewTextBoxColumn();
            timer1 = new System.Windows.Forms.Timer(components);
            statusStrip1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, lblConnectionStatus, toolStripStatusLabel3, lblQueueCount, toolStripStatusLabel5, lblProcessingCount });
            statusStrip1.Location = new Point(0, 659);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1017, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(63, 17);
            toolStripStatusLabel1.Text = "连接状态: ";
            // 
            // lblConnectionStatus
            // 
            lblConnectionStatus.ForeColor = Color.Red;
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Size = new Size(44, 17);
            lblConnectionStatus.Text = "未连接";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(63, 17);
            toolStripStatusLabel3.Text = "队列数量: ";
            // 
            // lblQueueCount
            // 
            lblQueueCount.Name = "lblQueueCount";
            lblQueueCount.Size = new Size(15, 17);
            lblQueueCount.Text = "0";
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(51, 17);
            toolStripStatusLabel5.Text = "处理中: ";
            // 
            // lblProcessingCount
            // 
            lblProcessingCount.Name = "lblProcessingCount";
            lblProcessingCount.Size = new Size(15, 17);
            lblProcessingCount.Text = "0";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 80);
            panel1.Controls.Add(btnStartStop);
            panel1.Controls.Add(btnAddFile);
            panel1.Controls.Add(btnConfig);
            panel1.Controls.Add(txtMonitorPath);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1017, 100);
            panel1.TabIndex = 1;
            // 
            // btnStartStop
            // 
            btnStartStop.BackColor = Color.FromArgb(0, 120, 215);
            btnStartStop.FlatStyle = FlatStyle.Flat;
            btnStartStop.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnStartStop.ForeColor = Color.White;
            btnStartStop.Location = new Point(780, 30);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(120, 40);
            btnStartStop.TabIndex = 4;
            btnStartStop.Text = "启动监控";
            btnStartStop.UseVisualStyleBackColor = false;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // btnAddFile
            // 
            btnAddFile.BackColor = Color.FromArgb(0, 120, 215);
            btnAddFile.FlatStyle = FlatStyle.Flat;
            btnAddFile.Font = new Font("Segoe UI", 10.2F);
            btnAddFile.ForeColor = Color.White;
            btnAddFile.Location = new Point(654, 30);
            btnAddFile.Name = "btnAddFile";
            btnAddFile.Size = new Size(120, 40);
            btnAddFile.TabIndex = 3;
            btnAddFile.Text = "手动添加文件";
            btnAddFile.UseVisualStyleBackColor = false;
            btnAddFile.Click += btnAddFile_Click;
            // 
            // btnConfig
            // 
            btnConfig.BackColor = Color.FromArgb(0, 120, 215);
            btnConfig.FlatStyle = FlatStyle.Flat;
            btnConfig.Font = new Font("Segoe UI", 10.2F);
            btnConfig.ForeColor = Color.White;
            btnConfig.Location = new Point(528, 30);
            btnConfig.Name = "btnConfig";
            btnConfig.Size = new Size(120, 40);
            btnConfig.TabIndex = 2;
            btnConfig.Text = "配置";
            btnConfig.UseVisualStyleBackColor = false;
            btnConfig.Click += btnConfig_Click;
            // 
            // txtMonitorPath
            // 
            txtMonitorPath.Font = new Font("Segoe UI", 10.2F);
            txtMonitorPath.Location = new Point(120, 35);
            txtMonitorPath.Name = "txtMonitorPath";
            txtMonitorPath.Size = new Size(400, 26);
            txtMonitorPath.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 38);
            label1.Name = "label1";
            label1.Size = new Size(72, 19);
            label1.TabIndex = 0;
            label1.Text = "监控目录: ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnClearLog);
            groupBox1.Controls.Add(dgvLog);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI", 10.2F);
            groupBox1.Location = new Point(0, 100);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1017, 559);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "系统日志";
            // 
            // btnClearLog
            // 
            btnClearLog.BackColor = Color.FromArgb(64, 64, 80);
            btnClearLog.Dock = DockStyle.Bottom;
            btnClearLog.FlatStyle = FlatStyle.Flat;
            btnClearLog.Font = new Font("Segoe UI", 10.2F);
            btnClearLog.ForeColor = Color.White;
            btnClearLog.Location = new Point(3, 526);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(1011, 30);
            btnClearLog.TabIndex = 3;
            btnClearLog.Text = "清空日志";
            btnClearLog.UseVisualStyleBackColor = false;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.AllowUserToDeleteRows = false;
            dgvLog.AllowUserToOrderColumns = true;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Columns.AddRange(new DataGridViewColumn[] { colTime, colLevel, colMessage });
            dgvLog.Dock = DockStyle.Top;
            dgvLog.Location = new Point(3, 22);
            dgvLog.Name = "dgvLog";
            dgvLog.ReadOnly = true;
            dgvLog.RowHeadersVisible = false;
            dgvLog.RowHeadersWidth = 51;
            dgvLog.RowTemplate.Height = 29;
            dgvLog.Size = new Size(1011, 542);
            dgvLog.TabIndex = 0;
            // 
            // colTime
            // 
            colTime.DataPropertyName = "Time";
            colTime.HeaderText = "时间";
            colTime.MinimumWidth = 6;
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.Width = 180;
            // 
            // colLevel
            // 
            colLevel.DataPropertyName = "Level";
            colLevel.HeaderText = "级别";
            colLevel.MinimumWidth = 6;
            colLevel.Name = "colLevel";
            colLevel.ReadOnly = true;
            // 
            // colMessage
            // 
            colMessage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMessage.DataPropertyName = "Message";
            colMessage.HeaderText = "消息";
            colMessage.MinimumWidth = 6;
            colMessage.Name = "colMessage";
            colMessage.ReadOnly = true;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(1017, 681);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "MES数据采集上报系统";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lblConnectionStatus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel lblQueueCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;
        private System.Windows.Forms.ToolStripStatusLabel lblProcessingCount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnStartStop;
        private System.Windows.Forms.Button btnAddFile;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.TextBox txtMonitorPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLevel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMessage;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnClearLog;
    }
}
