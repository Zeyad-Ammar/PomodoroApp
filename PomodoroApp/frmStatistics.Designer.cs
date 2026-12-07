namespace PomodoroApp
{
    partial class frmStatistics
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStatistics));
            this.btnClose = new System.Windows.Forms.Button();
            this.lbTitle = new System.Windows.Forms.Label();
            this.lbTotalStudyBlocks = new System.Windows.Forms.Label();
            this.lbTotalSessions = new System.Windows.Forms.Label();
            this.lbTotalShortBreaks = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbTotalTimeOfStudying = new System.Windows.Forms.Label();
            this.lbAvgSessionTime = new System.Windows.Forms.Label();
            this.lbMaxSessionTime = new System.Windows.Forms.Label();
            this.lbAvgSessionsPerStudyBlock = new System.Windows.Forms.Label();
            this.lbSessionsInStudyBlock = new System.Windows.Forms.Label();
            this.lbAvgShortBreak = new System.Windows.Forms.Label();
            this.lbTotalLongBreaks = new System.Windows.Forms.Label();
            this.lbAvgLongBreak = new System.Windows.Forms.Label();
            this.btnStudyBlocksHistory = new System.Windows.Forms.Button();
            this.btnSessionsHistory = new System.Windows.Forms.Button();
            this.btnBreaksHistory = new System.Windows.Forms.Button();
            this.lbTotalSessionsValue = new System.Windows.Forms.Label();
            this.lbTotalTimeOfStudyingValue = new System.Windows.Forms.Label();
            this.lbAvgSessionTimeValue = new System.Windows.Forms.Label();
            this.lbMaxSessionTimeValue = new System.Windows.Forms.Label();
            this.lbAvgSessionsPerStudyBlockValue = new System.Windows.Forms.Label();
            this.lbMaxSessionsInStudyBlockValue = new System.Windows.Forms.Label();
            this.lbTotalShortBreaksValue = new System.Windows.Forms.Label();
            this.lbAvgShortBreakTimeValue = new System.Windows.Forms.Label();
            this.lbTotalLongBreaksValue = new System.Windows.Forms.Label();
            this.lbAvgLongBreakTimeValue = new System.Windows.Forms.Label();
            this.lbTotalStudyBlocksValue = new System.Windows.Forms.Label();
            this.lbMinSessionsInStudyBlock = new System.Windows.Forms.Label();
            this.lbMinSessionsInStudyBlockValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(1564, 805);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(205, 66);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lbTitle
            // 
            this.lbTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTitle.AutoSize = true;
            this.lbTitle.Font = new System.Drawing.Font("Times New Roman", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitle.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.lbTitle.Location = new System.Drawing.Point(842, 9);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(345, 90);
            this.lbTitle.TabIndex = 1;
            this.lbTitle.Text = "Statistics";
            // 
            // lbTotalStudyBlocks
            // 
            this.lbTotalStudyBlocks.AutoSize = true;
            this.lbTotalStudyBlocks.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalStudyBlocks.ForeColor = System.Drawing.Color.DimGray;
            this.lbTotalStudyBlocks.Location = new System.Drawing.Point(5, 452);
            this.lbTotalStudyBlocks.Name = "lbTotalStudyBlocks";
            this.lbTotalStudyBlocks.Size = new System.Drawing.Size(324, 42);
            this.lbTotalStudyBlocks.TabIndex = 2;
            this.lbTotalStudyBlocks.Text = "Total Study Blocks:";
            this.lbTotalStudyBlocks.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbTotalSessions
            // 
            this.lbTotalSessions.AutoSize = true;
            this.lbTotalSessions.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalSessions.ForeColor = System.Drawing.Color.Navy;
            this.lbTotalSessions.Location = new System.Drawing.Point(5, 2);
            this.lbTotalSessions.Name = "lbTotalSessions";
            this.lbTotalSessions.Size = new System.Drawing.Size(248, 42);
            this.lbTotalSessions.TabIndex = 3;
            this.lbTotalSessions.Text = "Total Sessions:";
            this.lbTotalSessions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbTotalShortBreaks
            // 
            this.lbTotalShortBreaks.AutoSize = true;
            this.lbTotalShortBreaks.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalShortBreaks.ForeColor = System.Drawing.Color.Chocolate;
            this.lbTotalShortBreaks.Location = new System.Drawing.Point(5, 272);
            this.lbTotalShortBreaks.Name = "lbTotalShortBreaks";
            this.lbTotalShortBreaks.Size = new System.Drawing.Size(325, 42);
            this.lbTotalShortBreaks.TabIndex = 4;
            this.lbTotalShortBreaks.Text = "Total Short Breaks:";
            this.lbTotalShortBreaks.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Inset;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.03413F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.90899F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.08191F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.97497F));
            this.tableLayoutPanel1.Controls.Add(this.label4, 3, 6);
            this.tableLayoutPanel1.Controls.Add(this.label3, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.lbMinSessionsInStudyBlockValue, 3, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbMinSessionsInStudyBlock, 2, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalStudyBlocksValue, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgLongBreakTimeValue, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalLongBreaksValue, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgShortBreakTimeValue, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalShortBreaksValue, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionsInStudyBlockValue, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionsPerStudyBlockValue, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionTimeValue, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionTimeValue, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalTimeOfStudyingValue, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalSessions, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalTimeOfStudying, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionTime, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionTime, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionsPerStudyBlock, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbSessionsInStudyBlock, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalShortBreaks, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgShortBreak, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalLongBreaks, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgLongBreak, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalStudyBlocks, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalSessionsValue, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 2, 6);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 149);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1758, 600);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // lbTotalTimeOfStudying
            // 
            this.lbTotalTimeOfStudying.AutoSize = true;
            this.lbTotalTimeOfStudying.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalTimeOfStudying.ForeColor = System.Drawing.Color.Navy;
            this.lbTotalTimeOfStudying.Location = new System.Drawing.Point(881, 2);
            this.lbTotalTimeOfStudying.Name = "lbTotalTimeOfStudying";
            this.lbTotalTimeOfStudying.Size = new System.Drawing.Size(390, 42);
            this.lbTotalTimeOfStudying.TabIndex = 10;
            this.lbTotalTimeOfStudying.Text = "Total Time of Studying:";
            this.lbTotalTimeOfStudying.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgSessionTime
            // 
            this.lbAvgSessionTime.AutoSize = true;
            this.lbAvgSessionTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionTime.ForeColor = System.Drawing.Color.Navy;
            this.lbAvgSessionTime.Location = new System.Drawing.Point(5, 92);
            this.lbAvgSessionTime.Name = "lbAvgSessionTime";
            this.lbAvgSessionTime.Size = new System.Drawing.Size(301, 42);
            this.lbAvgSessionTime.TabIndex = 8;
            this.lbAvgSessionTime.Text = "Avg Session Time:";
            this.lbAvgSessionTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMaxSessionTime
            // 
            this.lbMaxSessionTime.AutoSize = true;
            this.lbMaxSessionTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionTime.ForeColor = System.Drawing.Color.Navy;
            this.lbMaxSessionTime.Location = new System.Drawing.Point(881, 92);
            this.lbMaxSessionTime.Name = "lbMaxSessionTime";
            this.lbMaxSessionTime.Size = new System.Drawing.Size(295, 42);
            this.lbMaxSessionTime.TabIndex = 11;
            this.lbMaxSessionTime.Text = "Max session time:";
            this.lbMaxSessionTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgSessionsPerStudyBlock
            // 
            this.lbAvgSessionsPerStudyBlock.AutoSize = true;
            this.lbAvgSessionsPerStudyBlock.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionsPerStudyBlock.ForeColor = System.Drawing.Color.Navy;
            this.lbAvgSessionsPerStudyBlock.Location = new System.Drawing.Point(5, 182);
            this.lbAvgSessionsPerStudyBlock.Name = "lbAvgSessionsPerStudyBlock";
            this.lbAvgSessionsPerStudyBlock.Size = new System.Drawing.Size(477, 42);
            this.lbAvgSessionsPerStudyBlock.TabIndex = 9;
            this.lbAvgSessionsPerStudyBlock.Text = "Avg Sessions per study block:";
            this.lbAvgSessionsPerStudyBlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbSessionsInStudyBlock
            // 
            this.lbSessionsInStudyBlock.AutoSize = true;
            this.lbSessionsInStudyBlock.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSessionsInStudyBlock.ForeColor = System.Drawing.Color.Navy;
            this.lbSessionsInStudyBlock.Location = new System.Drawing.Point(881, 182);
            this.lbSessionsInStudyBlock.Name = "lbSessionsInStudyBlock";
            this.lbSessionsInStudyBlock.Size = new System.Drawing.Size(475, 42);
            this.lbSessionsInStudyBlock.TabIndex = 12;
            this.lbSessionsInStudyBlock.Text = "Max Sessions in Study block:";
            this.lbSessionsInStudyBlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgShortBreak
            // 
            this.lbAvgShortBreak.AutoSize = true;
            this.lbAvgShortBreak.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgShortBreak.ForeColor = System.Drawing.Color.Chocolate;
            this.lbAvgShortBreak.Location = new System.Drawing.Point(881, 272);
            this.lbAvgShortBreak.Name = "lbAvgShortBreak";
            this.lbAvgShortBreak.Size = new System.Drawing.Size(445, 42);
            this.lbAvgShortBreak.TabIndex = 6;
            this.lbAvgShortBreak.Text = "Average Short Break Time:";
            this.lbAvgShortBreak.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbTotalLongBreaks
            // 
            this.lbTotalLongBreaks.AutoSize = true;
            this.lbTotalLongBreaks.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalLongBreaks.ForeColor = System.Drawing.Color.Brown;
            this.lbTotalLongBreaks.Location = new System.Drawing.Point(5, 362);
            this.lbTotalLongBreaks.Name = "lbTotalLongBreaks";
            this.lbTotalLongBreaks.Size = new System.Drawing.Size(320, 42);
            this.lbTotalLongBreaks.TabIndex = 5;
            this.lbTotalLongBreaks.Text = "Total Long Breaks:";
            this.lbTotalLongBreaks.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgLongBreak
            // 
            this.lbAvgLongBreak.AutoSize = true;
            this.lbAvgLongBreak.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgLongBreak.ForeColor = System.Drawing.Color.Brown;
            this.lbAvgLongBreak.Location = new System.Drawing.Point(881, 362);
            this.lbAvgLongBreak.Name = "lbAvgLongBreak";
            this.lbAvgLongBreak.Size = new System.Drawing.Size(440, 42);
            this.lbAvgLongBreak.TabIndex = 7;
            this.lbAvgLongBreak.Text = "Average Long Break Time:";
            this.lbAvgLongBreak.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnStudyBlocksHistory
            // 
            this.btnStudyBlocksHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnStudyBlocksHistory.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnStudyBlocksHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.btnStudyBlocksHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudyBlocksHistory.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudyBlocksHistory.Location = new System.Drawing.Point(22, 801);
            this.btnStudyBlocksHistory.Name = "btnStudyBlocksHistory";
            this.btnStudyBlocksHistory.Size = new System.Drawing.Size(392, 74);
            this.btnStudyBlocksHistory.TabIndex = 13;
            this.btnStudyBlocksHistory.Text = "Study Blocks History";
            this.btnStudyBlocksHistory.UseVisualStyleBackColor = false;
            // 
            // btnSessionsHistory
            // 
            this.btnSessionsHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnSessionsHistory.BackColor = System.Drawing.Color.SpringGreen;
            this.btnSessionsHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnSessionsHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSessionsHistory.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSessionsHistory.Location = new System.Drawing.Point(536, 801);
            this.btnSessionsHistory.Name = "btnSessionsHistory";
            this.btnSessionsHistory.Size = new System.Drawing.Size(392, 74);
            this.btnSessionsHistory.TabIndex = 14;
            this.btnSessionsHistory.Text = "Sessions History";
            this.btnSessionsHistory.UseVisualStyleBackColor = false;
            // 
            // btnBreaksHistory
            // 
            this.btnBreaksHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnBreaksHistory.BackColor = System.Drawing.Color.DarkOrange;
            this.btnBreaksHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBreaksHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBreaksHistory.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBreaksHistory.Location = new System.Drawing.Point(1050, 801);
            this.btnBreaksHistory.Name = "btnBreaksHistory";
            this.btnBreaksHistory.Size = new System.Drawing.Size(392, 74);
            this.btnBreaksHistory.TabIndex = 15;
            this.btnBreaksHistory.Text = "Breaks History";
            this.btnBreaksHistory.UseVisualStyleBackColor = false;
            // 
            // lbTotalSessionsValue
            // 
            this.lbTotalSessionsValue.AutoSize = true;
            this.lbTotalSessionsValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalSessionsValue.ForeColor = System.Drawing.Color.Navy;
            this.lbTotalSessionsValue.Location = new System.Drawing.Point(531, 2);
            this.lbTotalSessionsValue.Name = "lbTotalSessionsValue";
            this.lbTotalSessionsValue.Size = new System.Drawing.Size(47, 39);
            this.lbTotalSessionsValue.TabIndex = 13;
            this.lbTotalSessionsValue.Text = "??";
            // 
            // lbTotalTimeOfStudyingValue
            // 
            this.lbTotalTimeOfStudyingValue.AutoSize = true;
            this.lbTotalTimeOfStudyingValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalTimeOfStudyingValue.ForeColor = System.Drawing.Color.Navy;
            this.lbTotalTimeOfStudyingValue.Location = new System.Drawing.Point(1443, 2);
            this.lbTotalTimeOfStudyingValue.Name = "lbTotalTimeOfStudyingValue";
            this.lbTotalTimeOfStudyingValue.Size = new System.Drawing.Size(47, 39);
            this.lbTotalTimeOfStudyingValue.TabIndex = 14;
            this.lbTotalTimeOfStudyingValue.Text = "??";
            // 
            // lbAvgSessionTimeValue
            // 
            this.lbAvgSessionTimeValue.AutoSize = true;
            this.lbAvgSessionTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionTimeValue.ForeColor = System.Drawing.Color.Navy;
            this.lbAvgSessionTimeValue.Location = new System.Drawing.Point(531, 92);
            this.lbAvgSessionTimeValue.Name = "lbAvgSessionTimeValue";
            this.lbAvgSessionTimeValue.Size = new System.Drawing.Size(47, 39);
            this.lbAvgSessionTimeValue.TabIndex = 15;
            this.lbAvgSessionTimeValue.Text = "??";
            // 
            // lbMaxSessionTimeValue
            // 
            this.lbMaxSessionTimeValue.AutoSize = true;
            this.lbMaxSessionTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionTimeValue.ForeColor = System.Drawing.Color.Navy;
            this.lbMaxSessionTimeValue.Location = new System.Drawing.Point(1443, 92);
            this.lbMaxSessionTimeValue.Name = "lbMaxSessionTimeValue";
            this.lbMaxSessionTimeValue.Size = new System.Drawing.Size(47, 39);
            this.lbMaxSessionTimeValue.TabIndex = 16;
            this.lbMaxSessionTimeValue.Text = "??";
            // 
            // lbAvgSessionsPerStudyBlockValue
            // 
            this.lbAvgSessionsPerStudyBlockValue.AutoSize = true;
            this.lbAvgSessionsPerStudyBlockValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionsPerStudyBlockValue.ForeColor = System.Drawing.Color.Navy;
            this.lbAvgSessionsPerStudyBlockValue.Location = new System.Drawing.Point(531, 182);
            this.lbAvgSessionsPerStudyBlockValue.Name = "lbAvgSessionsPerStudyBlockValue";
            this.lbAvgSessionsPerStudyBlockValue.Size = new System.Drawing.Size(47, 39);
            this.lbAvgSessionsPerStudyBlockValue.TabIndex = 17;
            this.lbAvgSessionsPerStudyBlockValue.Text = "??";
            // 
            // lbMaxSessionsInStudyBlockValue
            // 
            this.lbMaxSessionsInStudyBlockValue.AutoSize = true;
            this.lbMaxSessionsInStudyBlockValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionsInStudyBlockValue.ForeColor = System.Drawing.Color.Navy;
            this.lbMaxSessionsInStudyBlockValue.Location = new System.Drawing.Point(1443, 182);
            this.lbMaxSessionsInStudyBlockValue.Name = "lbMaxSessionsInStudyBlockValue";
            this.lbMaxSessionsInStudyBlockValue.Size = new System.Drawing.Size(47, 39);
            this.lbMaxSessionsInStudyBlockValue.TabIndex = 18;
            this.lbMaxSessionsInStudyBlockValue.Text = "??";
            // 
            // lbTotalShortBreaksValue
            // 
            this.lbTotalShortBreaksValue.AutoSize = true;
            this.lbTotalShortBreaksValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalShortBreaksValue.ForeColor = System.Drawing.Color.Chocolate;
            this.lbTotalShortBreaksValue.Location = new System.Drawing.Point(531, 272);
            this.lbTotalShortBreaksValue.Name = "lbTotalShortBreaksValue";
            this.lbTotalShortBreaksValue.Size = new System.Drawing.Size(47, 39);
            this.lbTotalShortBreaksValue.TabIndex = 19;
            this.lbTotalShortBreaksValue.Text = "??";
            // 
            // lbAvgShortBreakTimeValue
            // 
            this.lbAvgShortBreakTimeValue.AutoSize = true;
            this.lbAvgShortBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgShortBreakTimeValue.ForeColor = System.Drawing.Color.Chocolate;
            this.lbAvgShortBreakTimeValue.Location = new System.Drawing.Point(1443, 272);
            this.lbAvgShortBreakTimeValue.Name = "lbAvgShortBreakTimeValue";
            this.lbAvgShortBreakTimeValue.Size = new System.Drawing.Size(47, 39);
            this.lbAvgShortBreakTimeValue.TabIndex = 20;
            this.lbAvgShortBreakTimeValue.Text = "??";
            // 
            // lbTotalLongBreaksValue
            // 
            this.lbTotalLongBreaksValue.AutoSize = true;
            this.lbTotalLongBreaksValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalLongBreaksValue.ForeColor = System.Drawing.Color.Brown;
            this.lbTotalLongBreaksValue.Location = new System.Drawing.Point(531, 362);
            this.lbTotalLongBreaksValue.Name = "lbTotalLongBreaksValue";
            this.lbTotalLongBreaksValue.Size = new System.Drawing.Size(47, 39);
            this.lbTotalLongBreaksValue.TabIndex = 21;
            this.lbTotalLongBreaksValue.Text = "??";
            // 
            // lbAvgLongBreakTimeValue
            // 
            this.lbAvgLongBreakTimeValue.AutoSize = true;
            this.lbAvgLongBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgLongBreakTimeValue.ForeColor = System.Drawing.Color.Brown;
            this.lbAvgLongBreakTimeValue.Location = new System.Drawing.Point(1443, 362);
            this.lbAvgLongBreakTimeValue.Name = "lbAvgLongBreakTimeValue";
            this.lbAvgLongBreakTimeValue.Size = new System.Drawing.Size(47, 39);
            this.lbAvgLongBreakTimeValue.TabIndex = 22;
            this.lbAvgLongBreakTimeValue.Text = "??";
            // 
            // lbTotalStudyBlocksValue
            // 
            this.lbTotalStudyBlocksValue.AutoSize = true;
            this.lbTotalStudyBlocksValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalStudyBlocksValue.ForeColor = System.Drawing.Color.DimGray;
            this.lbTotalStudyBlocksValue.Location = new System.Drawing.Point(531, 452);
            this.lbTotalStudyBlocksValue.Name = "lbTotalStudyBlocksValue";
            this.lbTotalStudyBlocksValue.Size = new System.Drawing.Size(47, 39);
            this.lbTotalStudyBlocksValue.TabIndex = 23;
            this.lbTotalStudyBlocksValue.Text = "??";
            // 
            // lbMinSessionsInStudyBlock
            // 
            this.lbMinSessionsInStudyBlock.AutoSize = true;
            this.lbMinSessionsInStudyBlock.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinSessionsInStudyBlock.ForeColor = System.Drawing.Color.Navy;
            this.lbMinSessionsInStudyBlock.Location = new System.Drawing.Point(881, 452);
            this.lbMinSessionsInStudyBlock.Name = "lbMinSessionsInStudyBlock";
            this.lbMinSessionsInStudyBlock.Size = new System.Drawing.Size(469, 42);
            this.lbMinSessionsInStudyBlock.TabIndex = 24;
            this.lbMinSessionsInStudyBlock.Text = "Min Sessions in Study block:";
            this.lbMinSessionsInStudyBlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMinSessionsInStudyBlockValue
            // 
            this.lbMinSessionsInStudyBlockValue.AutoSize = true;
            this.lbMinSessionsInStudyBlockValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinSessionsInStudyBlockValue.ForeColor = System.Drawing.Color.Navy;
            this.lbMinSessionsInStudyBlockValue.Location = new System.Drawing.Point(1443, 452);
            this.lbMinSessionsInStudyBlockValue.Name = "lbMinSessionsInStudyBlockValue";
            this.lbMinSessionsInStudyBlockValue.Size = new System.Drawing.Size(47, 39);
            this.lbMinSessionsInStudyBlockValue.TabIndex = 25;
            this.lbMinSessionsInStudyBlockValue.Text = "??";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(5, 542);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 42);
            this.label1.TabIndex = 26;
            this.label1.Text = "Min Session time:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(881, 542);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(287, 42);
            this.label2.TabIndex = 27;
            this.label2.Text = "Min Break Time:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(531, 542);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 39);
            this.label3.TabIndex = 28;
            this.label3.Text = "??";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Navy;
            this.label4.Location = new System.Drawing.Point(1443, 542);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 39);
            this.label4.TabIndex = 29;
            this.label4.Text = "??";
            // 
            // frmStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1782, 883);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStudyBlocksHistory);
            this.Controls.Add(this.btnSessionsHistory);
            this.Controls.Add(this.btnBreaksHistory);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Statistics";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Label lbTotalStudyBlocks;
        private System.Windows.Forms.Label lbTotalSessions;
        private System.Windows.Forms.Label lbTotalShortBreaks;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lbTotalLongBreaks;
        private System.Windows.Forms.Label lbAvgShortBreak;
        private System.Windows.Forms.Label lbAvgLongBreak;
        private System.Windows.Forms.Label lbAvgSessionTime;
        private System.Windows.Forms.Label lbAvgSessionsPerStudyBlock;
        private System.Windows.Forms.Label lbTotalTimeOfStudying;
        private System.Windows.Forms.Label lbMaxSessionTime;
        private System.Windows.Forms.Label lbSessionsInStudyBlock;
        private System.Windows.Forms.Button btnStudyBlocksHistory;
        private System.Windows.Forms.Button btnSessionsHistory;
        private System.Windows.Forms.Button btnBreaksHistory;
        private System.Windows.Forms.Label lbTotalStudyBlocksValue;
        private System.Windows.Forms.Label lbAvgLongBreakTimeValue;
        private System.Windows.Forms.Label lbTotalLongBreaksValue;
        private System.Windows.Forms.Label lbAvgShortBreakTimeValue;
        private System.Windows.Forms.Label lbTotalShortBreaksValue;
        private System.Windows.Forms.Label lbMaxSessionsInStudyBlockValue;
        private System.Windows.Forms.Label lbAvgSessionsPerStudyBlockValue;
        private System.Windows.Forms.Label lbMaxSessionTimeValue;
        private System.Windows.Forms.Label lbAvgSessionTimeValue;
        private System.Windows.Forms.Label lbTotalTimeOfStudyingValue;
        private System.Windows.Forms.Label lbTotalSessionsValue;
        private System.Windows.Forms.Label lbMinSessionsInStudyBlockValue;
        private System.Windows.Forms.Label lbMinSessionsInStudyBlock;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}