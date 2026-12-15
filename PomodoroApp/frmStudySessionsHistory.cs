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
    public partial class frmStudySessionsHistory : Form
    {
        private DataTable _studySessions;
        public frmStudySessionsHistory()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Configure_DataGridView()
        {
            dgvStudySessions.AutoGenerateColumns = true;
            dgvStudySessions.ReadOnly = true;
            dgvStudySessions.AllowUserToAddRows = false;
            dgvStudySessions.AllowUserToDeleteRows = false;
            dgvStudySessions.AllowUserToResizeRows = false;
            dgvStudySessions.MultiSelect = false;
            dgvStudySessions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudySessions.RowHeadersVisible = false;
            dgvStudySessions.BorderStyle = BorderStyle.None;
            dgvStudySessions.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvStudySessions.GridColor =
                Color.FromArgb(235, 238, 242);

            dgvStudySessions.BackgroundColor = Color.White;
            dgvStudySessions.EnableHeadersVisualStyles = false;

            // Header
            dgvStudySessions.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvStudySessions.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvStudySessions.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            dgvStudySessions.ColumnHeadersHeight = 45;
            dgvStudySessions.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            dgvStudySessions.DefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvStudySessions.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvStudySessions.DefaultCellStyle.BackColor =
                Color.White;

            dgvStudySessions.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvStudySessions.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvStudySessions.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvStudySessions.RowTemplate.Height = 48;
        }
        private void CustomizeColumns()
        {
            dgvStudySessions.Columns["StudyingTime"].HeaderText =
                "Studying Time";

            dgvStudySessions.Columns["ActualTakenTime"].HeaderText =
                "Actual Time";

            dgvStudySessions.Columns["WastedPausedTime"].HeaderText =
                "Paused Time";

            dgvStudySessions.Columns["StartTime"].HeaderText =
                "Started At";

            dgvStudySessions.Columns["EndTime"].HeaderText =
                "Ended At";

            dgvStudySessions.Columns["StudyBlockSessionNumber"].HeaderText =
                "#";

            // Formatting
            dgvStudySessions.Columns["StudyingTime"].DefaultCellStyle.Format =
                "N0 'min'";

            dgvStudySessions.Columns["ActualTakenTime"].DefaultCellStyle.Format =
                "N0 'min'";

            dgvStudySessions.Columns["WastedPausedTime"].DefaultCellStyle.Format =
                "N0 'min'";

            dgvStudySessions.Columns["StartTime"].DefaultCellStyle.Format =
                "dd MMM yyyy, hh:mm tt";

            dgvStudySessions.Columns["EndTime"].DefaultCellStyle.Format =
                "dd MMM yyyy, hh:mm tt";

            // Alignment
            dgvStudySessions.Columns["StudyBlockSessionNumber"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["StudyingTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["ActualTakenTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["WastedPausedTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }
        private async Task Fill_DataGridView()
        {
            _studySessions =
                await BussinessLayer.StudySession.GetAllStudySessionsAsync();

            dgvStudySessions.DataSource = null;
            dgvStudySessions.DataSource = _studySessions;

            if (dgvStudySessions.Columns.Count == 0)
                return;

            // Column headers
            dgvStudySessions.Columns["StudyBlockSessionNumber"].HeaderText =
                "Session #";

            dgvStudySessions.Columns["StudyingTime"].HeaderText =
                "Studying Time";

            dgvStudySessions.Columns["ActualTakenTime"].HeaderText =
                "Actual Time";

            dgvStudySessions.Columns["WastedPausedTime"].HeaderText =
                "Paused Time";

            dgvStudySessions.Columns["StartTime"].HeaderText =
                "Start Time";

            dgvStudySessions.Columns["EndTime"].HeaderText =
                "End Time";


            // Date formatting
            dgvStudySessions.Columns["StartTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            dgvStudySessions.Columns["EndTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";


            // Duration formatting
            dgvStudySessions.Columns["StudyingTime"].DefaultCellStyle.Format =
                "N0 'min'";

            dgvStudySessions.Columns["ActualTakenTime"].DefaultCellStyle.Format =
                "N0 'min'";

            dgvStudySessions.Columns["WastedPausedTime"].DefaultCellStyle.Format =
                "N0 'min'";


            // Alignment
            dgvStudySessions.Columns["StudyBlockSessionNumber"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["StudyingTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["ActualTakenTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["WastedPausedTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudySessions.Columns["StartTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvStudySessions.Columns["EndTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;


            // Widths
            dgvStudySessions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudySessions.Columns["StudyBlockSessionNumber"].FillWeight = 65;
            dgvStudySessions.Columns["StudyingTime"].FillWeight = 85;
            dgvStudySessions.Columns["ActualTakenTime"].FillWeight = 85;
            dgvStudySessions.Columns["WastedPausedTime"].FillWeight = 85;
            dgvStudySessions.Columns["StartTime"].FillWeight = 150;
            dgvStudySessions.Columns["EndTime"].FillWeight = 150;
        }
        private  void frmStudySessionsHistory_Shown(object sender, EventArgs e)
        {
            Configure_DataGridView();
            Fill_DataGridView();
        }
    }
}
