namespace Indiv_Variant3_WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            threadsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            startType1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            startType2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            startType3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            manageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            deleteFirstToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            clearLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            panelTop = new System.Windows.Forms.Panel();
            lblTypesInfo = new System.Windows.Forms.Label();
            lblThreadsInfo = new System.Windows.Forms.Label();
            lblResourcesInfo = new System.Windows.Forms.Label();
            numMaxResources = new System.Windows.Forms.NumericUpDown();
            lblResCaption = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            dgvThreads = new System.Windows.Forms.DataGridView();
            rtbLog = new System.Windows.Forms.RichTextBox();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            timerRefresh = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxResources).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThreads).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { threadsToolStripMenuItem, manageToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new System.Windows.Forms.Padding(8, 3, 0, 3);
            menuStrip1.Size = new System.Drawing.Size(1320, 33);
            menuStrip1.TabIndex = 0;
            // 
            // threadsToolStripMenuItem
            // 
            threadsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { startType1ToolStripMenuItem, startType2ToolStripMenuItem, startType3ToolStripMenuItem });
            threadsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            threadsToolStripMenuItem.Name = "threadsToolStripMenuItem";
            threadsToolStripMenuItem.Size = new System.Drawing.Size(78, 27);
            threadsToolStripMenuItem.Text = "Потоки";
            // 
            // startType1ToolStripMenuItem
            // 
            startType1ToolStripMenuItem.Name = "startType1ToolStripMenuItem";
            startType1ToolStripMenuItem.Size = new System.Drawing.Size(323, 28);
            startType1ToolStripMenuItem.Text = "Запустити потік типу 1 (1 ресурс)";
            startType1ToolStripMenuItem.Click += startType1ToolStripMenuItem_Click;
            // 
            // startType2ToolStripMenuItem
            // 
            startType2ToolStripMenuItem.Name = "startType2ToolStripMenuItem";
            startType2ToolStripMenuItem.Size = new System.Drawing.Size(323, 28);
            startType2ToolStripMenuItem.Text = "Запустити потік типу 2 (2 ресурси)";
            startType2ToolStripMenuItem.Click += startType2ToolStripMenuItem_Click;
            // 
            // startType3ToolStripMenuItem
            // 
            startType3ToolStripMenuItem.Name = "startType3ToolStripMenuItem";
            startType3ToolStripMenuItem.Size = new System.Drawing.Size(323, 28);
            startType3ToolStripMenuItem.Text = "Запустити потік типу 3 (3 ресурси)";
            startType3ToolStripMenuItem.Click += startType3ToolStripMenuItem_Click;
            // 
            // manageToolStripMenuItem
            // 
            manageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { deleteFirstToolStripMenuItem, clearLogToolStripMenuItem, exitToolStripMenuItem });
            manageToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            manageToolStripMenuItem.Name = "manageToolStripMenuItem";
            manageToolStripMenuItem.Size = new System.Drawing.Size(102, 27);
            manageToolStripMenuItem.Text = "Керування";
            // 
            // deleteFirstToolStripMenuItem
            // 
            deleteFirstToolStripMenuItem.Name = "deleteFirstToolStripMenuItem";
            deleteFirstToolStripMenuItem.Size = new System.Drawing.Size(312, 28);
            deleteFirstToolStripMenuItem.Text = "Видалити перший потік";
            deleteFirstToolStripMenuItem.Click += deleteFirstToolStripMenuItem_Click;
            // 
            // clearLogToolStripMenuItem
            // 
            clearLogToolStripMenuItem.Name = "clearLogToolStripMenuItem";
            clearLogToolStripMenuItem.Size = new System.Drawing.Size(312, 28);
            clearLogToolStripMenuItem.Text = "Очистити журнал";
            clearLogToolStripMenuItem.Click += clearLogToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(312, 28);
            exitToolStripMenuItem.Text = "Вихід";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.White;
            panelTop.Controls.Add(lblTypesInfo);
            panelTop.Controls.Add(lblThreadsInfo);
            panelTop.Controls.Add(lblResourcesInfo);
            panelTop.Controls.Add(numMaxResources);
            panelTop.Controls.Add(lblResCaption);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 33);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(1320, 122);
            panelTop.TabIndex = 1;
            // 
            // lblTypesInfo
            // 
            lblTypesInfo.AutoSize = true;
            lblTypesInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblTypesInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTypesInfo.Location = new System.Drawing.Point(560, 86);
            lblTypesInfo.Name = "lblTypesInfo";
            lblTypesInfo.Size = new System.Drawing.Size(200, 25);
            lblTypesInfo.TabIndex = 5;
            lblTypesInfo.Text = "Тип 1: 0   Тип 2: 0   Тип 3: 0";
            // 
            // lblThreadsInfo
            // 
            lblThreadsInfo.AutoSize = true;
            lblThreadsInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblThreadsInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblThreadsInfo.Location = new System.Drawing.Point(560, 54);
            lblThreadsInfo.Name = "lblThreadsInfo";
            lblThreadsInfo.Size = new System.Drawing.Size(336, 25);
            lblThreadsInfo.TabIndex = 4;
            lblThreadsInfo.Text = "Потоки: 0   Працює: 0   Очікує: 0   Видаляється: 0";
            // 
            // lblResourcesInfo
            // 
            lblResourcesInfo.AutoSize = true;
            lblResourcesInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblResourcesInfo.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            lblResourcesInfo.Location = new System.Drawing.Point(560, 18);
            lblResourcesInfo.Name = "lblResourcesInfo";
            lblResourcesInfo.Size = new System.Drawing.Size(139, 25);
            lblResourcesInfo.TabIndex = 3;
            lblResourcesInfo.Text = "Ресурси: 0 / 6";
            // 
            // numMaxResources
            // 
            numMaxResources.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numMaxResources.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            numMaxResources.Location = new System.Drawing.Point(323, 72);
            numMaxResources.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numMaxResources.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaxResources.Name = "numMaxResources";
            numMaxResources.Size = new System.Drawing.Size(88, 31);
            numMaxResources.TabIndex = 2;
            numMaxResources.Value = new decimal(new int[] { 6, 0, 0, 0 });
            numMaxResources.ValueChanged += numMaxResources_ValueChanged;
            // 
            // lblResCaption
            // 
            lblResCaption.AutoSize = true;
            lblResCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblResCaption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblResCaption.Location = new System.Drawing.Point(28, 74);
            lblResCaption.Name = "lblResCaption";
            lblResCaption.Size = new System.Drawing.Size(286, 25);
            lblResCaption.TabIndex = 1;
            lblResCaption.Text = "Максимальна кількість ресурсів:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblTitle.Location = new System.Drawing.Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(424, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Потоки трьох типів і ресурси";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer1.Location = new System.Drawing.Point(0, 155);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dgvThreads);
            splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(16, 16, 8, 16);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(rtbLog);
            splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(8, 16, 16, 16);
            splitContainer1.Size = new System.Drawing.Size(1320, 569);
            splitContainer1.SplitterDistance = 830;
            splitContainer1.TabIndex = 2;
            // 
            // dgvThreads
            // 
            dgvThreads.AllowUserToAddRows = false;
            dgvThreads.AllowUserToDeleteRows = false;
            dgvThreads.BackgroundColor = System.Drawing.Color.White;
            dgvThreads.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvThreads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThreads.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvThreads.Location = new System.Drawing.Point(16, 16);
            dgvThreads.MultiSelect = false;
            dgvThreads.Name = "dgvThreads";
            dgvThreads.ReadOnly = true;
            dgvThreads.RowHeadersVisible = false;
            dgvThreads.RowHeadersWidth = 51;
            dgvThreads.RowTemplate.Height = 29;
            dgvThreads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvThreads.Size = new System.Drawing.Size(806, 537);
            dgvThreads.TabIndex = 0;
            // 
            // rtbLog
            // 
            rtbLog.BackColor = System.Drawing.Color.White;
            rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbLog.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            rtbLog.Location = new System.Drawing.Point(8, 16);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new System.Drawing.Size(462, 537);
            rtbLog.TabIndex = 0;
            rtbLog.Text = "";
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new System.Drawing.Point(0, 724);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(1320, 26);
            statusStrip1.TabIndex = 3;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.ForeColor = System.Drawing.Color.White;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new System.Drawing.Size(142, 20);
            toolStripStatusLabel1.Text = "Готово до роботи";
            // 
            // timerRefresh
            // 
            timerRefresh.Enabled = true;
            timerRefresh.Interval = 250;
            timerRefresh.Tick += timerRefresh_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1320, 750);
            Controls.Add(splitContainer1);
            Controls.Add(panelTop);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new System.Drawing.Size(1180, 720);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Варіант 3 - Багатопотокова програма з ресурсами";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxResources).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThreads).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem threadsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem startType1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem startType2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem startType3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteFirstToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearLogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblResCaption;
        private System.Windows.Forms.NumericUpDown numMaxResources;
        private System.Windows.Forms.Label lblResourcesInfo;
        private System.Windows.Forms.Label lblThreadsInfo;
        private System.Windows.Forms.Label lblTypesInfo;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvThreads;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Timer timerRefresh;
    }
}