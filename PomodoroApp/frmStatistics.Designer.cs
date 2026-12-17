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
            this.lbTotalSessionsValue = new System.Windows.Forms.Label();
            this.lbMinSessionsInStudyBlock = new System.Windows.Forms.Label();
            this.lbMinSessionsInStudyBlockValue = new System.Windows.Forms.Label();
            this.lbMinSessiontime = new System.Windows.Forms.Label();
            this.lbMinSessionTimeValue = new System.Windows.Forms.Label();
            this.lbMaxSessionTime = new System.Windows.Forms.Label();
            this.lbMaxSessionTimeValue = new System.Windows.Forms.Label();
            this.lbAvgSessionTime = new System.Windows.Forms.Label();
            this.lbAvgSessionTimeValue = new System.Windows.Forms.Label();
            this.lbAvgShortBreakTime = new System.Windows.Forms.Label();
            this.lbAvgShortBreakTimeValue = new System.Windows.Forms.Label();
            this.lbMinShortBreakTimeValue = new System.Windows.Forms.Label();
            this.lbTotalShortBreaksValue = new System.Windows.Forms.Label();
            this.lbMinShortBreakTime = new System.Windows.Forms.Label();
            this.lbMaxShortBreakTime = new System.Windows.Forms.Label();
            this.lbMaxShortBreakTimeValue = new System.Windows.Forms.Label();
            this.lbTotalLongBreaks = new System.Windows.Forms.Label();
            this.lbTotalLongBreaksValue = new System.Windows.Forms.Label();
            this.lbMaxLongBreaksTime = new System.Windows.Forms.Label();
            this.lbMaxLongBreaksTimeValue = new System.Windows.Forms.Label();
            this.lbMinLongBreakTime = new System.Windows.Forms.Label();
            this.lbMinLongBreakTimeValue = new System.Windows.Forms.Label();
            this.lbAvgLongBreakTime = new System.Windows.Forms.Label();
            this.lbAvgLongBreakTimeValue = new System.Windows.Forms.Label();
            this.lbTotalStudyBlocksValue = new System.Windows.Forms.Label();
            this.lbMaxSessionsInStudyBlock = new System.Windows.Forms.Label();
            this.lbMaxSessionsInStudyBlockValue = new System.Windows.Forms.Label();
            this.lbAvgSessionsPerStudyBlock = new System.Windows.Forms.Label();
            this.lbAvgSessionsPerStudyBlockValue = new System.Windows.Forms.Label();
            this.lbTotalTimeOfStudyingValue = new System.Windows.Forms.Label();
            this.lbTotalTimeOfStudying = new System.Windows.Forms.Label();
            this.btnStudyBlocksHistory = new System.Windows.Forms.Button();
            this.btnSessionsHistory = new System.Windows.Forms.Button();
            this.btnBreaksHistory = new System.Windows.Forms.Button();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnFilter = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(1695, 932);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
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
            this.lbTitle.Location = new System.Drawing.Point(851, 9);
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
            this.lbTotalStudyBlocks.Location = new System.Drawing.Point(5, 476);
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
            this.lbTotalShortBreaks.Location = new System.Drawing.Point(5, 160);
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
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.32614F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.55988F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.11851F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.99548F));
            this.tableLayoutPanel1.Controls.Add(this.lbTotalSessions, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalSessionsValue, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbMinSessionsInStudyBlock, 2, 7);
            this.tableLayoutPanel1.Controls.Add(this.lbMinSessionsInStudyBlockValue, 3, 7);
            this.tableLayoutPanel1.Controls.Add(this.lbMinSessiontime, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbMinSessionTimeValue, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionTime, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionTimeValue, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionTime, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionTimeValue, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgShortBreakTime, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgShortBreakTimeValue, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalShortBreaks, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbMinShortBreakTimeValue, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalShortBreaksValue, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbMinShortBreakTime, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxShortBreakTime, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxShortBreakTimeValue, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalLongBreaks, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalLongBreaksValue, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxLongBreaksTime, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxLongBreaksTimeValue, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbMinLongBreakTime, 2, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbMinLongBreakTimeValue, 3, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgLongBreakTime, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgLongBreakTimeValue, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalStudyBlocks, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.lbTotalStudyBlocksValue, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionsInStudyBlock, 2, 6);
            this.tableLayoutPanel1.Controls.Add(this.lbMaxSessionsInStudyBlockValue, 3, 6);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionsPerStudyBlock, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.lbAvgSessionsPerStudyBlockValue, 1, 7);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(8, 256);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 8;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1893, 635);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // lbTotalSessionsValue
            // 
            this.lbTotalSessionsValue.AutoSize = true;
            this.lbTotalSessionsValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalSessionsValue.ForeColor = System.Drawing.Color.Navy;
            this.lbTotalSessionsValue.Location = new System.Drawing.Point(615, 2);
            this.lbTotalSessionsValue.Name = "lbTotalSessionsValue";
            this.lbTotalSessionsValue.Size = new System.Drawing.Size(47, 37);
            this.lbTotalSessionsValue.TabIndex = 13;
            this.lbTotalSessionsValue.Text = "??";
            // 
            // lbMinSessionsInStudyBlock
            // 
            this.lbMinSessionsInStudyBlock.AutoSize = true;
            this.lbMinSessionsInStudyBlock.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinSessionsInStudyBlock.ForeColor = System.Drawing.Color.DimGray;
            this.lbMinSessionsInStudyBlock.Location = new System.Drawing.Point(947, 555);
            this.lbMinSessionsInStudyBlock.Name = "lbMinSessionsInStudyBlock";
            this.lbMinSessionsInStudyBlock.Size = new System.Drawing.Size(590, 42);
            this.lbMinSessionsInStudyBlock.TabIndex = 24;
            this.lbMinSessionsInStudyBlock.Text = "Minimum Sessions # in Study Block:";
            this.lbMinSessionsInStudyBlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMinSessionsInStudyBlockValue
            // 
            this.lbMinSessionsInStudyBlockValue.AutoSize = true;
            this.lbMinSessionsInStudyBlockValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinSessionsInStudyBlockValue.ForeColor = System.Drawing.Color.DimGray;
            this.lbMinSessionsInStudyBlockValue.Location = new System.Drawing.Point(1553, 555);
            this.lbMinSessionsInStudyBlockValue.Name = "lbMinSessionsInStudyBlockValue";
            this.lbMinSessionsInStudyBlockValue.Size = new System.Drawing.Size(47, 37);
            this.lbMinSessionsInStudyBlockValue.TabIndex = 25;
            this.lbMinSessionsInStudyBlockValue.Text = "??";
            // 
            // lbMinSessiontime
            // 
            this.lbMinSessiontime.AutoSize = true;
            this.lbMinSessiontime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinSessiontime.ForeColor = System.Drawing.Color.Navy;
            this.lbMinSessiontime.Location = new System.Drawing.Point(947, 81);
            this.lbMinSessiontime.Name = "lbMinSessiontime";
            this.lbMinSessiontime.Size = new System.Drawing.Size(396, 42);
            this.lbMinSessiontime.TabIndex = 26;
            this.lbMinSessiontime.Text = "Minimum Session Time:";
            this.lbMinSessiontime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMinSessionTimeValue
            // 
            this.lbMinSessionTimeValue.AutoSize = true;
            this.lbMinSessionTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinSessionTimeValue.ForeColor = System.Drawing.Color.Navy;
            this.lbMinSessionTimeValue.Location = new System.Drawing.Point(1553, 81);
            this.lbMinSessionTimeValue.Name = "lbMinSessionTimeValue";
            this.lbMinSessionTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbMinSessionTimeValue.TabIndex = 28;
            this.lbMinSessionTimeValue.Text = "??";
            // 
            // lbMaxSessionTime
            // 
            this.lbMaxSessionTime.AutoSize = true;
            this.lbMaxSessionTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionTime.ForeColor = System.Drawing.Color.Navy;
            this.lbMaxSessionTime.Location = new System.Drawing.Point(947, 2);
            this.lbMaxSessionTime.Name = "lbMaxSessionTime";
            this.lbMaxSessionTime.Size = new System.Drawing.Size(402, 42);
            this.lbMaxSessionTime.TabIndex = 11;
            this.lbMaxSessionTime.Text = "Maximum Session Time:";
            this.lbMaxSessionTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMaxSessionTimeValue
            // 
            this.lbMaxSessionTimeValue.AutoSize = true;
            this.lbMaxSessionTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionTimeValue.ForeColor = System.Drawing.Color.Navy;
            this.lbMaxSessionTimeValue.Location = new System.Drawing.Point(1553, 2);
            this.lbMaxSessionTimeValue.Name = "lbMaxSessionTimeValue";
            this.lbMaxSessionTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbMaxSessionTimeValue.TabIndex = 16;
            this.lbMaxSessionTimeValue.Text = "??";
            // 
            // lbAvgSessionTime
            // 
            this.lbAvgSessionTime.AutoSize = true;
            this.lbAvgSessionTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionTime.ForeColor = System.Drawing.Color.Navy;
            this.lbAvgSessionTime.Location = new System.Drawing.Point(5, 81);
            this.lbAvgSessionTime.Name = "lbAvgSessionTime";
            this.lbAvgSessionTime.Size = new System.Drawing.Size(368, 42);
            this.lbAvgSessionTime.TabIndex = 8;
            this.lbAvgSessionTime.Text = "Average Session Time:";
            this.lbAvgSessionTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgSessionTimeValue
            // 
            this.lbAvgSessionTimeValue.AutoSize = true;
            this.lbAvgSessionTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionTimeValue.ForeColor = System.Drawing.Color.Navy;
            this.lbAvgSessionTimeValue.Location = new System.Drawing.Point(615, 81);
            this.lbAvgSessionTimeValue.Name = "lbAvgSessionTimeValue";
            this.lbAvgSessionTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbAvgSessionTimeValue.TabIndex = 15;
            this.lbAvgSessionTimeValue.Text = "??";
            // 
            // lbAvgShortBreakTime
            // 
            this.lbAvgShortBreakTime.AutoSize = true;
            this.lbAvgShortBreakTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgShortBreakTime.ForeColor = System.Drawing.Color.Chocolate;
            this.lbAvgShortBreakTime.Location = new System.Drawing.Point(5, 239);
            this.lbAvgShortBreakTime.Name = "lbAvgShortBreakTime";
            this.lbAvgShortBreakTime.Size = new System.Drawing.Size(445, 42);
            this.lbAvgShortBreakTime.TabIndex = 6;
            this.lbAvgShortBreakTime.Text = "Average Short Break Time:";
            this.lbAvgShortBreakTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgShortBreakTimeValue
            // 
            this.lbAvgShortBreakTimeValue.AutoSize = true;
            this.lbAvgShortBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgShortBreakTimeValue.ForeColor = System.Drawing.Color.Chocolate;
            this.lbAvgShortBreakTimeValue.Location = new System.Drawing.Point(615, 239);
            this.lbAvgShortBreakTimeValue.Name = "lbAvgShortBreakTimeValue";
            this.lbAvgShortBreakTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbAvgShortBreakTimeValue.TabIndex = 20;
            this.lbAvgShortBreakTimeValue.Text = "??";
            // 
            // lbMinShortBreakTimeValue
            // 
            this.lbMinShortBreakTimeValue.AutoSize = true;
            this.lbMinShortBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinShortBreakTimeValue.ForeColor = System.Drawing.Color.Chocolate;
            this.lbMinShortBreakTimeValue.Location = new System.Drawing.Point(1553, 239);
            this.lbMinShortBreakTimeValue.Name = "lbMinShortBreakTimeValue";
            this.lbMinShortBreakTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbMinShortBreakTimeValue.TabIndex = 29;
            this.lbMinShortBreakTimeValue.Text = "??";
            // 
            // lbTotalShortBreaksValue
            // 
            this.lbTotalShortBreaksValue.AutoSize = true;
            this.lbTotalShortBreaksValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalShortBreaksValue.ForeColor = System.Drawing.Color.Chocolate;
            this.lbTotalShortBreaksValue.Location = new System.Drawing.Point(615, 160);
            this.lbTotalShortBreaksValue.Name = "lbTotalShortBreaksValue";
            this.lbTotalShortBreaksValue.Size = new System.Drawing.Size(47, 37);
            this.lbTotalShortBreaksValue.TabIndex = 19;
            this.lbTotalShortBreaksValue.Text = "??";
            // 
            // lbMinShortBreakTime
            // 
            this.lbMinShortBreakTime.AutoSize = true;
            this.lbMinShortBreakTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinShortBreakTime.ForeColor = System.Drawing.Color.Chocolate;
            this.lbMinShortBreakTime.Location = new System.Drawing.Point(947, 239);
            this.lbMinShortBreakTime.Name = "lbMinShortBreakTime";
            this.lbMinShortBreakTime.Size = new System.Drawing.Size(473, 42);
            this.lbMinShortBreakTime.TabIndex = 27;
            this.lbMinShortBreakTime.Text = "Minimum Short Break Time:";
            this.lbMinShortBreakTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMaxShortBreakTime
            // 
            this.lbMaxShortBreakTime.AutoSize = true;
            this.lbMaxShortBreakTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxShortBreakTime.ForeColor = System.Drawing.Color.Chocolate;
            this.lbMaxShortBreakTime.Location = new System.Drawing.Point(947, 160);
            this.lbMaxShortBreakTime.Name = "lbMaxShortBreakTime";
            this.lbMaxShortBreakTime.Size = new System.Drawing.Size(479, 42);
            this.lbMaxShortBreakTime.TabIndex = 30;
            this.lbMaxShortBreakTime.Text = "Maximum Short Break Time:";
            this.lbMaxShortBreakTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMaxShortBreakTimeValue
            // 
            this.lbMaxShortBreakTimeValue.AutoSize = true;
            this.lbMaxShortBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxShortBreakTimeValue.ForeColor = System.Drawing.Color.Chocolate;
            this.lbMaxShortBreakTimeValue.Location = new System.Drawing.Point(1553, 160);
            this.lbMaxShortBreakTimeValue.Name = "lbMaxShortBreakTimeValue";
            this.lbMaxShortBreakTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbMaxShortBreakTimeValue.TabIndex = 31;
            this.lbMaxShortBreakTimeValue.Text = "??";
            // 
            // lbTotalLongBreaks
            // 
            this.lbTotalLongBreaks.AutoSize = true;
            this.lbTotalLongBreaks.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalLongBreaks.ForeColor = System.Drawing.Color.Brown;
            this.lbTotalLongBreaks.Location = new System.Drawing.Point(5, 318);
            this.lbTotalLongBreaks.Name = "lbTotalLongBreaks";
            this.lbTotalLongBreaks.Size = new System.Drawing.Size(320, 42);
            this.lbTotalLongBreaks.TabIndex = 5;
            this.lbTotalLongBreaks.Text = "Total Long Breaks:";
            this.lbTotalLongBreaks.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbTotalLongBreaksValue
            // 
            this.lbTotalLongBreaksValue.AutoSize = true;
            this.lbTotalLongBreaksValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalLongBreaksValue.ForeColor = System.Drawing.Color.Brown;
            this.lbTotalLongBreaksValue.Location = new System.Drawing.Point(615, 318);
            this.lbTotalLongBreaksValue.Name = "lbTotalLongBreaksValue";
            this.lbTotalLongBreaksValue.Size = new System.Drawing.Size(47, 37);
            this.lbTotalLongBreaksValue.TabIndex = 21;
            this.lbTotalLongBreaksValue.Text = "??";
            // 
            // lbMaxLongBreaksTime
            // 
            this.lbMaxLongBreaksTime.AutoSize = true;
            this.lbMaxLongBreaksTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxLongBreaksTime.ForeColor = System.Drawing.Color.Brown;
            this.lbMaxLongBreaksTime.Location = new System.Drawing.Point(947, 318);
            this.lbMaxLongBreaksTime.Name = "lbMaxLongBreaksTime";
            this.lbMaxLongBreaksTime.Size = new System.Drawing.Size(474, 42);
            this.lbMaxLongBreaksTime.TabIndex = 34;
            this.lbMaxLongBreaksTime.Text = "Maximum Long Break Time:";
            this.lbMaxLongBreaksTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMaxLongBreaksTimeValue
            // 
            this.lbMaxLongBreaksTimeValue.AutoSize = true;
            this.lbMaxLongBreaksTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxLongBreaksTimeValue.ForeColor = System.Drawing.Color.Brown;
            this.lbMaxLongBreaksTimeValue.Location = new System.Drawing.Point(1553, 318);
            this.lbMaxLongBreaksTimeValue.Name = "lbMaxLongBreaksTimeValue";
            this.lbMaxLongBreaksTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbMaxLongBreaksTimeValue.TabIndex = 35;
            this.lbMaxLongBreaksTimeValue.Text = "??";
            // 
            // lbMinLongBreakTime
            // 
            this.lbMinLongBreakTime.AutoSize = true;
            this.lbMinLongBreakTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinLongBreakTime.ForeColor = System.Drawing.Color.Brown;
            this.lbMinLongBreakTime.Location = new System.Drawing.Point(947, 397);
            this.lbMinLongBreakTime.Name = "lbMinLongBreakTime";
            this.lbMinLongBreakTime.Size = new System.Drawing.Size(468, 42);
            this.lbMinLongBreakTime.TabIndex = 32;
            this.lbMinLongBreakTime.Text = "Minimum Long Break Time:";
            this.lbMinLongBreakTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMinLongBreakTimeValue
            // 
            this.lbMinLongBreakTimeValue.AutoSize = true;
            this.lbMinLongBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMinLongBreakTimeValue.ForeColor = System.Drawing.Color.Brown;
            this.lbMinLongBreakTimeValue.Location = new System.Drawing.Point(1553, 397);
            this.lbMinLongBreakTimeValue.Name = "lbMinLongBreakTimeValue";
            this.lbMinLongBreakTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbMinLongBreakTimeValue.TabIndex = 33;
            this.lbMinLongBreakTimeValue.Text = "??";
            // 
            // lbAvgLongBreakTime
            // 
            this.lbAvgLongBreakTime.AutoSize = true;
            this.lbAvgLongBreakTime.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgLongBreakTime.ForeColor = System.Drawing.Color.Brown;
            this.lbAvgLongBreakTime.Location = new System.Drawing.Point(5, 397);
            this.lbAvgLongBreakTime.Name = "lbAvgLongBreakTime";
            this.lbAvgLongBreakTime.Size = new System.Drawing.Size(440, 42);
            this.lbAvgLongBreakTime.TabIndex = 7;
            this.lbAvgLongBreakTime.Text = "Average Long Break Time:";
            this.lbAvgLongBreakTime.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgLongBreakTimeValue
            // 
            this.lbAvgLongBreakTimeValue.AutoSize = true;
            this.lbAvgLongBreakTimeValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgLongBreakTimeValue.ForeColor = System.Drawing.Color.Brown;
            this.lbAvgLongBreakTimeValue.Location = new System.Drawing.Point(615, 397);
            this.lbAvgLongBreakTimeValue.Name = "lbAvgLongBreakTimeValue";
            this.lbAvgLongBreakTimeValue.Size = new System.Drawing.Size(47, 37);
            this.lbAvgLongBreakTimeValue.TabIndex = 22;
            this.lbAvgLongBreakTimeValue.Text = "??";
            // 
            // lbTotalStudyBlocksValue
            // 
            this.lbTotalStudyBlocksValue.AutoSize = true;
            this.lbTotalStudyBlocksValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalStudyBlocksValue.ForeColor = System.Drawing.Color.DimGray;
            this.lbTotalStudyBlocksValue.Location = new System.Drawing.Point(615, 476);
            this.lbTotalStudyBlocksValue.Name = "lbTotalStudyBlocksValue";
            this.lbTotalStudyBlocksValue.Size = new System.Drawing.Size(47, 37);
            this.lbTotalStudyBlocksValue.TabIndex = 23;
            this.lbTotalStudyBlocksValue.Text = "??";
            // 
            // lbMaxSessionsInStudyBlock
            // 
            this.lbMaxSessionsInStudyBlock.AutoSize = true;
            this.lbMaxSessionsInStudyBlock.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionsInStudyBlock.ForeColor = System.Drawing.Color.DimGray;
            this.lbMaxSessionsInStudyBlock.Location = new System.Drawing.Point(947, 476);
            this.lbMaxSessionsInStudyBlock.Name = "lbMaxSessionsInStudyBlock";
            this.lbMaxSessionsInStudyBlock.Size = new System.Drawing.Size(592, 42);
            this.lbMaxSessionsInStudyBlock.TabIndex = 12;
            this.lbMaxSessionsInStudyBlock.Text = "Maximum Sessions # in Study block:";
            this.lbMaxSessionsInStudyBlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbMaxSessionsInStudyBlockValue
            // 
            this.lbMaxSessionsInStudyBlockValue.AutoSize = true;
            this.lbMaxSessionsInStudyBlockValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMaxSessionsInStudyBlockValue.ForeColor = System.Drawing.Color.DimGray;
            this.lbMaxSessionsInStudyBlockValue.Location = new System.Drawing.Point(1553, 476);
            this.lbMaxSessionsInStudyBlockValue.Name = "lbMaxSessionsInStudyBlockValue";
            this.lbMaxSessionsInStudyBlockValue.Size = new System.Drawing.Size(47, 37);
            this.lbMaxSessionsInStudyBlockValue.TabIndex = 18;
            this.lbMaxSessionsInStudyBlockValue.Text = "??";
            // 
            // lbAvgSessionsPerStudyBlock
            // 
            this.lbAvgSessionsPerStudyBlock.AutoSize = true;
            this.lbAvgSessionsPerStudyBlock.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionsPerStudyBlock.ForeColor = System.Drawing.Color.DimGray;
            this.lbAvgSessionsPerStudyBlock.Location = new System.Drawing.Point(5, 555);
            this.lbAvgSessionsPerStudyBlock.Name = "lbAvgSessionsPerStudyBlock";
            this.lbAvgSessionsPerStudyBlock.Size = new System.Drawing.Size(562, 42);
            this.lbAvgSessionsPerStudyBlock.TabIndex = 9;
            this.lbAvgSessionsPerStudyBlock.Text = "Average Sessions # in Study Block:";
            this.lbAvgSessionsPerStudyBlock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbAvgSessionsPerStudyBlockValue
            // 
            this.lbAvgSessionsPerStudyBlockValue.AutoSize = true;
            this.lbAvgSessionsPerStudyBlockValue.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAvgSessionsPerStudyBlockValue.ForeColor = System.Drawing.Color.DimGray;
            this.lbAvgSessionsPerStudyBlockValue.Location = new System.Drawing.Point(615, 555);
            this.lbAvgSessionsPerStudyBlockValue.Name = "lbAvgSessionsPerStudyBlockValue";
            this.lbAvgSessionsPerStudyBlockValue.Size = new System.Drawing.Size(47, 37);
            this.lbAvgSessionsPerStudyBlockValue.TabIndex = 17;
            this.lbAvgSessionsPerStudyBlockValue.Text = "??";
            // 
            // lbTotalTimeOfStudyingValue
            // 
            this.lbTotalTimeOfStudyingValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTotalTimeOfStudyingValue.AutoSize = true;
            this.lbTotalTimeOfStudyingValue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbTotalTimeOfStudyingValue.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalTimeOfStudyingValue.ForeColor = System.Drawing.Color.Blue;
            this.lbTotalTimeOfStudyingValue.Location = new System.Drawing.Point(534, 0);
            this.lbTotalTimeOfStudyingValue.Name = "lbTotalTimeOfStudyingValue";
            this.lbTotalTimeOfStudyingValue.Size = new System.Drawing.Size(262, 47);
            this.lbTotalTimeOfStudyingValue.TabIndex = 14;
            this.lbTotalTimeOfStudyingValue.Text = "??";
            // 
            // lbTotalTimeOfStudying
            // 
            this.lbTotalTimeOfStudying.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTotalTimeOfStudying.AutoSize = true;
            this.lbTotalTimeOfStudying.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbTotalTimeOfStudying.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalTimeOfStudying.ForeColor = System.Drawing.Color.Blue;
            this.lbTotalTimeOfStudying.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbTotalTimeOfStudying.Location = new System.Drawing.Point(3, 0);
            this.lbTotalTimeOfStudying.Name = "lbTotalTimeOfStudying";
            this.lbTotalTimeOfStudying.Size = new System.Drawing.Size(525, 47);
            this.lbTotalTimeOfStudying.TabIndex = 10;
            this.lbTotalTimeOfStudying.Text = "Total Time of Studying:";
            this.lbTotalTimeOfStudying.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnStudyBlocksHistory
            // 
            this.btnStudyBlocksHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStudyBlocksHistory.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnStudyBlocksHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.btnStudyBlocksHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudyBlocksHistory.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudyBlocksHistory.Location = new System.Drawing.Point(11, 932);
            this.btnStudyBlocksHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStudyBlocksHistory.Name = "btnStudyBlocksHistory";
            this.btnStudyBlocksHistory.Size = new System.Drawing.Size(392, 66);
            this.btnStudyBlocksHistory.TabIndex = 13;
            this.btnStudyBlocksHistory.Text = "Study Blocks History";
            this.btnStudyBlocksHistory.UseVisualStyleBackColor = false;
            this.btnStudyBlocksHistory.Click += new System.EventHandler(this.btnStudyBlocksHistory_Click);
            // 
            // btnSessionsHistory
            // 
            this.btnSessionsHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnSessionsHistory.BackColor = System.Drawing.Color.SpringGreen;
            this.btnSessionsHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnSessionsHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSessionsHistory.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSessionsHistory.Location = new System.Drawing.Point(576, 932);
            this.btnSessionsHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSessionsHistory.Name = "btnSessionsHistory";
            this.btnSessionsHistory.Size = new System.Drawing.Size(392, 66);
            this.btnSessionsHistory.TabIndex = 14;
            this.btnSessionsHistory.Text = "Sessions History";
            this.btnSessionsHistory.UseVisualStyleBackColor = false;
            this.btnSessionsHistory.Click += new System.EventHandler(this.btnSessionsHistory_Click);
            // 
            // btnBreaksHistory
            // 
            this.btnBreaksHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnBreaksHistory.BackColor = System.Drawing.Color.DarkOrange;
            this.btnBreaksHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBreaksHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBreaksHistory.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBreaksHistory.Location = new System.Drawing.Point(1141, 932);
            this.btnBreaksHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBreaksHistory.Name = "btnBreaksHistory";
            this.btnBreaksHistory.Size = new System.Drawing.Size(392, 66);
            this.btnBreaksHistory.TabIndex = 15;
            this.btnBreaksHistory.Text = "Breaks History";
            this.btnBreaksHistory.UseVisualStyleBackColor = false;
            this.btnBreaksHistory.Click += new System.EventHandler(this.btnBreaksHistory_Click);
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFromDate.Location = new System.Drawing.Point(272, 2);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(668, 42);
            this.dtpFromDate.TabIndex = 18;
            this.dtpFromDate.ValueChanged += new System.EventHandler(this.dtpFromDate_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 35);
            this.label1.TabIndex = 19;
            this.label1.Text = "From:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(946, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 35);
            this.label2.TabIndex = 21;
            this.label2.Text = "To:";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpToDate.Location = new System.Drawing.Point(1215, 2);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(671, 42);
            this.dtpToDate.TabIndex = 20;
            this.dtpToDate.ValueChanged += new System.EventHandler(this.dtpToDate_ValueChanged);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.71429F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.71429F));
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.dtpFromDate, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.dtpToDate, 3, 0);
            this.tableLayoutPanel2.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel2.ForeColor = System.Drawing.Color.Black;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(12, 118);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1889, 48);
            this.tableLayoutPanel2.TabIndex = 22;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 268F));
            this.tableLayoutPanel3.Controls.Add(this.lbTotalTimeOfStudying, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.lbTotalTimeOfStudyingValue, 1, 0);
            this.tableLayoutPanel3.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel3.Location = new System.Drawing.Point(630, 183);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(799, 62);
            this.tableLayoutPanel3.TabIndex = 23;
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumTurquoise;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(11, 175);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(227, 62);
            this.btnFilter.TabIndex = 24;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // frmStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1007);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStudyBlocksHistory);
            this.Controls.Add(this.btnSessionsHistory);
            this.Controls.Add(this.btnBreaksHistory);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Statistics";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Shown += new System.EventHandler(this.frmStatistics_ShownAsync);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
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
        private System.Windows.Forms.Label lbAvgShortBreakTime;
        private System.Windows.Forms.Label lbAvgLongBreakTime;
        private System.Windows.Forms.Label lbAvgSessionTime;
        private System.Windows.Forms.Label lbAvgSessionsPerStudyBlock;
        private System.Windows.Forms.Label lbTotalTimeOfStudying;
        private System.Windows.Forms.Label lbMaxSessionTime;
        private System.Windows.Forms.Label lbMaxSessionsInStudyBlock;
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
        private System.Windows.Forms.Label lbMinSessiontime;
        private System.Windows.Forms.Label lbMinShortBreakTime;
        private System.Windows.Forms.Label lbMinShortBreakTimeValue;
        private System.Windows.Forms.Label lbMinSessionTimeValue;
        private System.Windows.Forms.Label lbMaxShortBreakTimeValue;
        private System.Windows.Forms.Label lbMaxShortBreakTime;
        private System.Windows.Forms.Label lbMinLongBreakTimeValue;
        private System.Windows.Forms.Label lbMinLongBreakTime;
        private System.Windows.Forms.Label lbMaxLongBreaksTime;
        private System.Windows.Forms.Label lbMaxLongBreaksTimeValue;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btnFilter;
    }
}