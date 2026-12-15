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
            dgvBreaks.AutoGenerateColumns = true;
            dgvBreaks.ReadOnly = true;
            dgvBreaks.AllowUserToAddRows = false;
            dgvBreaks.AllowUserToDeleteRows = false;
            dgvBreaks.AllowUserToResizeRows = false;
            dgvBreaks.MultiSelect = false;
            dgvBreaks.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBreaks.RowHeadersVisible = false;
            dgvBreaks.BorderStyle = BorderStyle.None;
            dgvBreaks.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvBreaks.GridColor =
                Color.FromArgb(235, 238, 242);

            dgvBreaks.BackgroundColor = Color.White;
            dgvBreaks.EnableHeadersVisualStyles = false;

            // Header
            dgvBreaks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvBreaks.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvBreaks.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            dgvBreaks.ColumnHeadersHeight = 45;
            dgvBreaks.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            dgvBreaks.DefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvBreaks.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvBreaks.DefaultCellStyle.BackColor =
                Color.White;

            dgvBreaks.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvBreaks.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvBreaks.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvBreaks.RowTemplate.Height = 48;
        }

        private void CustomizeColumns()
        {
            dgvBreaks.Columns["StartTime"].HeaderText =
                "Started At";

            dgvBreaks.Columns["EndTime"].HeaderText =
                "Ended At";

            dgvBreaks.Columns["breakType"].HeaderText =
                "Break Type";

            dgvBreaks.Columns["BreakTime"].HeaderText =
                "Break Duration";

            dgvBreaks.Columns["ActualTimeUntilStartNextBlockSession"].HeaderText =
                "Time Until Next Session";


            // Date formatting
            dgvBreaks.Columns["StartTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            dgvBreaks.Columns["EndTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";


            // Alignment
            dgvBreaks.Columns["StartTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvBreaks.Columns["EndTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvBreaks.Columns["breakType"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvBreaks.Columns["BreakTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvBreaks.Columns["ActualTimeUntilStartNextBlockSession"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // Widths
            dgvBreaks.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBreaks.Columns["StartTime"].FillWeight = 145;
            dgvBreaks.Columns["EndTime"].FillWeight = 145;
            dgvBreaks.Columns["breakType"].FillWeight = 90;
            dgvBreaks.Columns["BreakTime"].FillWeight = 85;

            dgvBreaks.Columns["ActualTimeUntilStartNextBlockSession"]
                .FillWeight = 125;
        }

        private async Task Fill_DataGridView()
        {
            _breaks = await Break.GetBreaksHistoryAsync();

            dgvBreaks.DataSource = null;
            dgvBreaks.DataSource = _breaks;

            if (dgvBreaks.Columns.Count == 0)
                return;

            CustomizeColumns();
        }
        private async void frmBreaksHistory_Shown(object sender, EventArgs e)
        {
            Configure_DataGridView();

            await Fill_DataGridView();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
