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

        private async Task Fill_DataGridViewAsync()
        {

            await ctrlList.SetCtrlInfo("Study Sessions History", StudySession.GetAllStudySessionsAsync,StudySession.CountTotalStudySessions, this.Close, 14);

            if (ctrlList.DataGridView.Columns.Count == 0)
                return;

           
            
            // Column headers
            ctrlList.DataGridView.Columns["StudyBlockSessionNumber"].HeaderText =
                "Session #";

            ctrlList.DataGridView.Columns["StudyingTime"].HeaderText =
                "Studying Time";

            ctrlList.DataGridView.Columns["ActualTakenTime"].HeaderText =
                "Total Time";

            ctrlList.DataGridView.Columns["WastedPausedTime"].HeaderText =
                "Paused Time";

            ctrlList.DataGridView.Columns["StartTime"].HeaderText =
                "Start Time";

            ctrlList.DataGridView.Columns["EndTime"].HeaderText =
                "End Time";


            // Date formatting
            ctrlList.DataGridView.Columns["StartTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            ctrlList.DataGridView.Columns["EndTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";


            // Duration formatting
            ctrlList.DataGridView.Columns["StudyingTime"].DefaultCellStyle.Format =
                "N0 'min'";

            ctrlList.DataGridView.Columns["ActualTakenTime"].DefaultCellStyle.Format =
                "N0 'min'";

            ctrlList.DataGridView.Columns["WastedPausedTime"].DefaultCellStyle.Format =
                "N0 'min'";


            // Alignment
            ctrlList.DataGridView.Columns["StudyBlockSessionNumber"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["StudyingTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["ActualTakenTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["WastedPausedTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["StartTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            ctrlList.DataGridView.Columns["EndTime"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;


            // Widths
            ctrlList.DataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            ctrlList.DataGridView.Columns["StudyBlockSessionNumber"].FillWeight = 65;
            ctrlList.DataGridView.Columns["StudyingTime"].FillWeight = 85;
            ctrlList.DataGridView.Columns["ActualTakenTime"].FillWeight = 85;
            ctrlList.DataGridView.Columns["WastedPausedTime"].FillWeight = 85;
            ctrlList.DataGridView.Columns["StartTime"].FillWeight = 150;
            ctrlList.DataGridView.Columns["EndTime"].FillWeight = 150;
        }
        private async void frmStudySessionsHistory_Shown(object sender, EventArgs e)
        {
            Configure_DataGridView();
          
            await Fill_DataGridViewAsync();
        }

        
    }
}
