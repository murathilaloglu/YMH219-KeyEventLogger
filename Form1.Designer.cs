namespace YMH219_KeyEventLogger
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSecurityNotice;
        private System.Windows.Forms.Panel toolbarPanel;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.ListView lvLogs;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colEvent;
        private System.Windows.Forms.ColumnHeader colKey;
        private System.Windows.Forms.ColumnHeader colCode;
        private System.Windows.Forms.ColumnHeader colMod;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Label lblStatsTitle;
        private System.Windows.Forms.Label lblTotalEvents;
        private System.Windows.Forms.Label lblTotalPresses;
        private System.Windows.Forms.Label lblTopKeysTitle;
        private System.Windows.Forms.ListBox lbTopKeys;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusText;
        private System.Windows.Forms.ToolStripStatusLabel statusCount;
        private System.Windows.Forms.ToolStripStatusLabel statusStudent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblSecurityNotice = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.toolbarPanel = new System.Windows.Forms.Panel();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.lvLogs = new System.Windows.Forms.ListView();
            this.colTime = new System.Windows.Forms.ColumnHeader();
            this.colEvent = new System.Windows.Forms.ColumnHeader();
            this.colKey = new System.Windows.Forms.ColumnHeader();
            this.colCode = new System.Windows.Forms.ColumnHeader();
            this.colMod = new System.Windows.Forms.ColumnHeader();
            this.statsPanel = new System.Windows.Forms.Panel();
            this.lbTopKeys = new System.Windows.Forms.ListBox();
            this.lblTopKeysTitle = new System.Windows.Forms.Label();
            this.lblTotalPresses = new System.Windows.Forms.Label();
            this.lblTotalEvents = new System.Windows.Forms.Label();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusText = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStudent = new System.Windows.Forms.ToolStripStatusLabel();
            this.topPanel.SuspendLayout();
            this.toolbarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.statsPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(54)))));
            this.topPanel.Controls.Add(this.lblSecurityNotice);
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(884, 55);
            this.topPanel.TabIndex = 0;
            // 
            // lblSecurityNotice
            // 
            this.lblSecurityNotice.AutoSize = true;
            this.lblSecurityNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(204)))), ((int)(((byte)(0)))));
            this.lblSecurityNotice.Location = new System.Drawing.Point(14, 30);
            this.lblSecurityNotice.Name = "lblSecurityNotice";
            this.lblSecurityNotice.Size = new System.Drawing.Size(635, 15);
            this.lblSecurityNotice.TabIndex = 1;
            this.lblSecurityNotice.Text = "🛡️ Güvenlik Sınırı: Eğitsel amaçlıdır. Yalnızca pencere aktifken tuşlar yakalanır. Global izleme ve veri toplama yoktur.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(365, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "YMH219 - Key Event Logger (Eğitsel Keylogger)";
            // 
            // toolbarPanel
            // 
            this.toolbarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.toolbarPanel.Controls.Add(this.lblStatusBadge);
            this.toolbarPanel.Controls.Add(this.btnExport);
            this.toolbarPanel.Controls.Add(this.btnClear);
            this.toolbarPanel.Controls.Add(this.btnStop);
            this.toolbarPanel.Controls.Add(this.btnStart);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarPanel.Location = new System.Drawing.Point(0, 55);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.toolbarPanel.Size = new System.Drawing.Size(884, 46);
            this.toolbarPanel.TabIndex = 1;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.White;
            this.lblStatusBadge.Location = new System.Drawing.Point(440, 8);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Size = new System.Drawing.Size(160, 28);
            this.lblStatusBadge.TabIndex = 4;
            this.lblStatusBadge.Text = "⏹️ KAYIT DURDURULDU";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(315, 8);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(115, 28);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "💾 .txt Kaydet";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(215, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 28);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "🗑️ Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnStop.Enabled = false;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(115, 8);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(90, 28);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "⏹️ Durdur";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(15, 8);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(90, 28);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "▶️ Başlat";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 101);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.lvLogs);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.statsPanel);
            this.splitContainer.Size = new System.Drawing.Size(884, 436);
            this.splitContainer.SplitterDistance = 630;
            this.splitContainer.TabIndex = 2;
            // 
            // lvLogs
            // 
            this.lvLogs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTime,
            this.colEvent,
            this.colKey,
            this.colCode,
            this.colMod});
            this.lvLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvLogs.Font = new System.Drawing.Font("Consolas", 9F);
            this.lvLogs.FullRowSelect = true;
            this.lvLogs.GridLines = true;
            this.lvLogs.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvLogs.HideSelection = false;
            this.lvLogs.Location = new System.Drawing.Point(0, 0);
            this.lvLogs.Name = "lvLogs";
            this.lvLogs.Size = new System.Drawing.Size(630, 436);
            this.lvLogs.TabIndex = 0;
            this.lvLogs.UseCompatibleStateImageBehavior = false;
            this.lvLogs.View = System.Windows.Forms.View.Details;
            // 
            // colTime
            // 
            this.colTime.Text = "Zaman Damgası";
            this.colTime.Width = 150;
            // 
            // colEvent
            // 
            this.colEvent.Text = "Olay Türü";
            this.colEvent.Width = 90;
            // 
            // colKey
            // 
            this.colKey.Text = "Tuş Adı";
            this.colKey.Width = 120;
            // 
            // colCode
            // 
            this.colCode.Text = "Kod";
            this.colCode.Width = 70;
            // 
            // colMod
            // 
            this.colMod.Text = "Değiştiriciler";
            this.colMod.Width = 120;
            // 
            // statsPanel
            // 
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statsPanel.Controls.Add(this.lbTopKeys);
            this.statsPanel.Controls.Add(this.lblTopKeysTitle);
            this.statsPanel.Controls.Add(this.lblTotalPresses);
            this.statsPanel.Controls.Add(this.lblTotalEvents);
            this.statsPanel.Controls.Add(this.lblStatsTitle);
            this.statsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statsPanel.Location = new System.Drawing.Point(0, 0);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Padding = new System.Windows.Forms.Padding(12);
            this.statsPanel.Size = new System.Drawing.Size(250, 436);
            this.statsPanel.TabIndex = 0;
            // 
            // lbTopKeys
            // 
            this.lbTopKeys.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTopKeys.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lbTopKeys.FormattingEnabled = true;
            this.lbTopKeys.ItemHeight = 17;
            this.lbTopKeys.Location = new System.Drawing.Point(12, 160);
            this.lbTopKeys.Name = "lbTopKeys";
            this.lbTopKeys.Size = new System.Drawing.Size(224, 259);
            this.lbTopKeys.TabIndex = 4;
            // 
            // lblTopKeysTitle
            // 
            this.lblTopKeysTitle.AutoSize = true;
            this.lblTopKeysTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTopKeysTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.lblTopKeysTitle.Location = new System.Drawing.Point(12, 135);
            this.lblTopKeysTitle.Name = "lblTopKeysTitle";
            this.lblTopKeysTitle.Size = new System.Drawing.Size(161, 17);
            this.lblTopKeysTitle.TabIndex = 3;
            this.lblTopKeysTitle.Text = "🔥 En Sık Basılan Tuşlar:";
            // 
            // lblTotalPresses
            // 
            this.lblTotalPresses.AutoSize = true;
            this.lblTotalPresses.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTotalPresses.Location = new System.Drawing.Point(12, 85);
            this.lblTotalPresses.Name = "lblTotalPresses";
            this.lblTotalPresses.Size = new System.Drawing.Size(126, 17);
            this.lblTotalPresses.TabIndex = 2;
            this.lblTotalPresses.Text = "Tuş Basma Sayısı: 0";
            // 
            // lblTotalEvents
            // 
            this.lblTotalEvents.AutoSize = true;
            this.lblTotalEvents.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTotalEvents.Location = new System.Drawing.Point(12, 55);
            this.lblTotalEvents.Name = "lblTotalEvents";
            this.lblTotalEvents.Size = new System.Drawing.Size(134, 17);
            this.lblTotalEvents.TabIndex = 1;
            this.lblTotalEvents.Text = "Toplam Olay Sayısı: 0";
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.AutoSize = true;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.lblStatsTitle.Location = new System.Drawing.Point(12, 16);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.Size = new System.Drawing.Size(136, 20);
            this.lblStatsTitle.TabIndex = 0;
            this.lblStatsTitle.Text = "📊 Tuş İstatistikleri";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusText,
            this.statusCount,
            this.statusStudent});
            this.statusStrip.Location = new System.Drawing.Point(0, 537);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(884, 24);
            this.statusStrip.TabIndex = 3;
            // 
            // statusText
            // 
            this.statusText.Name = "statusText";
            this.statusText.Size = new System.Drawing.Size(439, 19);
            this.statusText.Spring = true;
            this.statusText.Text = "Hazır | Başlat butonuna basıp form aktifken tuşlara basınız.";
            this.statusText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statusCount
            // 
            this.statusCount.Name = "statusCount";
            this.statusCount.Size = new System.Drawing.Size(115, 19);
            this.statusCount.Text = "Toplam Kayıt: 0";
            // 
            // statusStudent
            // 
            this.statusStudent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.statusStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.statusStudent.Name = "statusStudent";
            this.statusStudent.Size = new System.Drawing.Size(315, 19);
            this.statusStudent.Text = "Mustafa Murat Hilaloğlu (240541025) - YMH219";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.statusStrip);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(780, 480);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Eğitsel Key Event Logger (Mustafa Murat Hilaloğlu)";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.toolbarPanel.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.statsPanel.ResumeLayout(false);
            this.statsPanel.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
