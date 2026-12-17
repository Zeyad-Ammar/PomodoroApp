using BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PomodoroApp
{
    public partial class frmBreaksHistory : Form
    {

        private DataTable _breaks;
        public frmBreaksHistory()
        {
            InitializeComponent();
        }

        private void Configure_DataGridView()
        {
            ctrlList.DataGridView.AutoGenerateColumns = true;
            ctrlList.DataGridView.ReadOnly = true;
            ctrlList.DataGridView.AllowUserToAddRows = false;
            ctrlList.DataGridView.AllowUserToDeleteRows = false;
            ctrlList.DataGridView.AllowUserToResizeRows = false;
            ctrlList.DataGridView.MultiSelect = false;
            ctrlList.DataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            ctrlList.DataGridView.RowHeadersVisible = false;
            ctrlList.DataGridView.BorderStyle = BorderStyle.None;
            ctrlList.DataGridView.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            ctrlList.DataGridView.GridColor =
                Color.FromArgb(235, 238, 242);

            ctrlList.DataGridView.BackgroundColor = Color.White;
            ctrlList.DataGridView.EnableHeadersVisualStyles = false;

            // Header
            ctrlList.DataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            ctrlList.DataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            ctrlList.DataGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            ctrlList.DataGridView.ColumnHeadersHeight = 45;
            ctrlList.DataGridView.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            ctrlList.DataGridView.DefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            ctrlList.DataGridView.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            ctrlList.DataGridView.DefaultCellStyle.BackColor =
                Color.White;

            ctrlList.DataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            ctrlList.DataGridView.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            ctrlList.DataGridView.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            ctrlList.DataGridView.RowTemplate.Height = 43;
        }

        private void CustomizeColumns()
        {
            ctrlList.DataGridView.Columns["StartTime"].HeaderText =
                "Start Time";

            ctrlList.DataGridView.Columns["EndTime"].HeaderText =
                "End Time";

            ctrlList.DataGridView.Columns["breakType"].HeaderText =
                "Break Type";

            ctrlList.DataGridView.Columns["BreakTime"].HeaderText =
                "Break Duration";

            ctrlList.DataGridView.Columns["ActualTimeUntilStartNextBlockSession"].HeaderText =
                "Time Until Next Session";


            // Date formatting
            ctrlList.DataGridView.Columns["StartTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            ctrlList.DataGridView.Columns["EndTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";


            // Alignment
            ctrlList.DataGridView.Columns["StartTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            ctrlList.DataGridView.Columns["EndTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            ctrlList.DataGridView.Columns["breakType"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["BreakTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["ActualTimeUntilStartNextBlockSession"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // Widths
            ctrlList.DataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            ctrlList.DataGridView.Columns["StartTime"].FillWeight = 145;
            ctrlList.DataGridView.Columns["EndTime"].FillWeight = 145;
            ctrlList.DataGridView.Columns["breakType"].FillWeight = 90;
            ctrlList.DataGridView.Columns["BreakTime"].FillWeight = 85;

            ctrlList.DataGridView.Columns["ActualTimeUntilStartNextBlockSession"]
                .FillWeight = 125;
        }

        private async void Fill_DataGridView()
        {
            await ctrlList.SetCtrlInfo("Breaks History", Break.GetBreaksHistoryAsync,Break.CountTotalBreaks,this.Close,14);


            if (ctrlList.DataGridView.Columns.Count == 0)
                return;

            CustomizeColumns();
        }
        private void frmBreaksHistory_Shown(object sender, EventArgs e)
        {
            Configure_DataGridView();

            Fill_DataGridView();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
