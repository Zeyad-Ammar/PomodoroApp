namespace PomodoroApp
{
    partial class mainScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainScreen));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lbTimer = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.lbSessionsCounter = new System.Windows.Forms.Label();
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.messagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.speakersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.historyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbTargetTime = new System.Windows.Forms.Label();
            this.lbMessage = new System.Windows.Forms.Label();
            this.MainMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lbTimer
            // 
            this.lbTimer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbTimer.AutoSize = true;
            this.lbTimer.Font = new System.Drawing.Font("MV Boli", 130.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTimer.ForeColor = System.Drawing.Color.Black;
            this.lbTimer.Location = new System.Drawing.Point(602, 293);
            this.lbTimer.Name = "lbTimer";
            this.lbTimer.Size = new System.Drawing.Size(801, 284);
            this.lbTimer.TabIndex = 0;
            this.lbTimer.Text = "00:00";
            this.lbTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            this.btnStart.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnStart.AutoSize = true;
            this.btnStart.Font = new System.Drawing.Font("Times New Roman", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(707, 676);
            this.btnStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(273, 68);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Start Focus";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPause
            // 
            this.btnPause.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPause.AutoSize = true;
            this.btnPause.Font = new System.Drawing.Font("Times New Roman", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.Location = new System.Drawing.Point(1019, 676);
            this.btnPause.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(273, 68);
            this.btnPause.TabIndex = 2;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // lbSessionsCounter
            // 
            this.lbSessionsCounter.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbSessionsCounter.Font = new System.Drawing.Font("Times New Roman", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSessionsCounter.ForeColor = System.Drawing.Color.Black;
            this.lbSessionsCounter.Location = new System.Drawing.Point(633, 9);
            this.lbSessionsCounter.Name = "lbSessionsCounter";
            this.lbSessionsCounter.Size = new System.Drawing.Size(739, 68);
            this.lbSessionsCounter.TabIndex = 3;
            this.lbSessionsCounter.Text = "Session 1";
            this.lbSessionsCounter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainMenu
            // 
            this.MainMenu.BackColor = System.Drawing.Color.Transparent;
            this.MainMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.MainMenu.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenu.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.messagesToolStripMenuItem,
            this.speakersToolStripMenuItem,
            this.historyToolStripMenuItem});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Margin = new System.Windows.Forms.Padding(5);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Padding = new System.Windows.Forms.Padding(5);
            this.MainMenu.Size = new System.Drawing.Size(214, 846);
            this.MainMenu.TabIndex = 5;
            this.MainMenu.Text = "Menu";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.AutoSize = false;
            this.settingsToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.settingsToolStripMenuItem.Image = global::PomodoroApp.Properties.Resources.cogwheel;
            this.settingsToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.settingsToolStripMenuItem.Margin = new System.Windows.Forms.Padding(5);
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(194, 60);
            this.settingsToolStripMenuItem.Text = "Settings";
            this.settingsToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
            // 
            // messagesToolStripMenuItem
            // 
            this.messagesToolStripMenuItem.AutoSize = false;
            this.messagesToolStripMenuItem.Image = global::PomodoroApp.Properties.Resources.encouragement;
            this.messagesToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.messagesToolStripMenuItem.Margin = new System.Windows.Forms.Padding(5);
            this.messagesToolStripMenuItem.Name = "messagesToolStripMenuItem";
            this.messagesToolStripMenuItem.Size = new System.Drawing.Size(194, 60);
            this.messagesToolStripMenuItem.Text = "Messages";
            this.messagesToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.messagesToolStripMenuItem.Click += new System.EventHandler(this.messagesToolStripMenuItem_Click);
            // 
            // speakersToolStripMenuItem
            // 
            this.speakersToolStripMenuItem.AutoSize = false;
            this.speakersToolStripMenuItem.Image = global::PomodoroApp.Properties.Resources.loud_speaker;
            this.speakersToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.speakersToolStripMenuItem.Name = "speakersToolStripMenuItem";
            this.speakersToolStripMenuItem.Size = new System.Drawing.Size(193, 60);
            this.speakersToolStripMenuItem.Text = "Speakers";
            this.speakersToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.speakersToolStripMenuItem.Click += new System.EventHandler(this.speakersToolStripMenuItem_Click);
            // 
            // historyToolStripMenuItem
            // 
            this.historyToolStripMenuItem.AutoSize = false;
            this.historyToolStripMenuItem.Image = global::PomodoroApp.Properties.Resources.statistics;
            this.historyToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.historyToolStripMenuItem.Name = "historyToolStripMenuItem";
            this.historyToolStripMenuItem.Size = new System.Drawing.Size(193, 60);
            this.historyToolStripMenuItem.Text = "Statistics";
            this.historyToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.historyToolStripMenuItem.Click += new System.EventHandler(this.historyToolStripMenuItem_Click);
            // 
            // lbTargetTime
            // 
            this.lbTargetTime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbTargetTime.BackColor = System.Drawing.Color.Transparent;
            this.lbTargetTime.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lbTargetTime.ForeColor = System.Drawing.Color.Green;
            this.lbTargetTime.Location = new System.Drawing.Point(637, 587);
            this.lbTargetTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTargetTime.Name = "lbTargetTime";
            this.lbTargetTime.Size = new System.Drawing.Size(739, 45);
            this.lbTargetTime.TabIndex = 6;
            this.lbTargetTime.Text = "Target Time (60)";
            this.lbTargetTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbMessage
            // 
            this.lbMessage.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbMessage.BackColor = System.Drawing.SystemColors.Control;
            this.lbMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMessage.Font = new System.Drawing.Font("Traditional Arabic", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lbMessage.ForeColor = System.Drawing.Color.Navy;
            this.lbMessage.Location = new System.Drawing.Point(209, 87);
            this.lbMessage.Name = "lbMessage";
            this.lbMessage.Size = new System.Drawing.Size(1595, 196);
            this.lbMessage.TabIndex = 7;
            this.lbMessage.Text = "Encouragement Message";
            this.lbMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // mainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1924, 846);
            this.Controls.Add(this.lbMessage);
            this.Controls.Add(this.lbTargetTime);
            this.Controls.Add(this.MainMenu);
            this.Controls.Add(this.lbSessionsCounter);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lbTimer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainMenu;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "mainScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pomodoro";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.mainScreen_FormClosing);
            this.Load += new System.EventHandler(this.mainScreen_Load);
            this.Shown += new System.EventHandler(this.mainScreen_Shown);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lbTimer;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Label lbSessionsCounter;
        private System.Windows.Forms.MenuStrip MainMenu;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.Label lbTargetTime;
        private System.Windows.Forms.ToolStripMenuItem messagesToolStripMenuItem;
        private System.Windows.Forms.Label lbMessage;
        private System.Windows.Forms.ToolStripMenuItem speakersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem historyToolStripMenuItem;
    }
}

