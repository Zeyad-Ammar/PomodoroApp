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
    public partial class frmStudyBlocksHistory : Form
    {
        private DataTable _studyBlocks;
        public frmStudyBlocksHistory()
        {
            InitializeComponent();
          
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Configure_DataGridView()
        {
            dgvStudyBlocks.AutoGenerateColumns = true;
            dgvStudyBlocks.ReadOnly = true;
            dgvStudyBlocks.AllowUserToAddRows = false;
            dgvStudyBlocks.AllowUserToDeleteRows = false;
            dgvStudyBlocks.AllowUserToResizeRows = false;
            dgvStudyBlocks.MultiSelect = false;
            dgvStudyBlocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvStudyBlocks.RowHeadersVisible = false;
            dgvStudyBlocks.BorderStyle = BorderStyle.None;
            dgvStudyBlocks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudyBlocks.GridColor = Color.FromArgb(235, 238, 242);

            dgvStudyBlocks.BackgroundColor = Color.White;
            dgvStudyBlocks.EnableHeadersVisualStyles = false;

            // Header
            dgvStudyBlocks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvStudyBlocks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStudyBlocks.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 18, FontStyle.Bold);

            dgvStudyBlocks.ColumnHeadersHeight = 45;
            dgvStudyBlocks.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            dgvStudyBlocks.DefaultCellStyle.Font =
                new Font("Segoe UI", 12,FontStyle.Bold);

            dgvStudyBlocks.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvStudyBlocks.DefaultCellStyle.BackColor = Color.White;

            dgvStudyBlocks.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvStudyBlocks.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvStudyBlocks.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvStudyBlocks.RowTemplate.Height = 42;

            dgvStudyBlocks.ColumnHeadersHeightSizeMode =
                 DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

      
        private async Task Fill_DataGridView()
        {
            _studyBlocks =await BussinessLayer.StudyBlock.GetAllStudyBlocksAsync();

            dgvStudyBlocks.DataSource = null;
            dgvStudyBlocks.DataSource = _studyBlocks;

            if (dgvStudyBlocks.Columns.Count == 0)
                return;

            // Column headers
            dgvStudyBlocks.Columns["StartTime"].HeaderText = "Start Time";
            dgvStudyBlocks.Columns["EndTime"].HeaderText = "End Time";
            dgvStudyBlocks.Columns["SessionsNumber"].HeaderText = "Sessions";
            dgvStudyBlocks.Columns["BreaksNumber"].HeaderText = "Breaks";
            dgvStudyBlocks.Columns["DurationMinutes"].HeaderText = "Duration";
            // Date formatting
            dgvStudyBlocks.Columns["StartTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            dgvStudyBlocks.Columns["EndTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            dgvStudyBlocks.Columns["DurationMinutes"]
                .DefaultCellStyle.Format = "N0";

            // Alignment
            dgvStudyBlocks.Columns["StartTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvStudyBlocks.Columns["EndTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvStudyBlocks.Columns["SessionsNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvStudyBlocks.Columns["BreaksNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;



            // Widths
            dgvStudyBlocks.AutoSizeColumnsMode =
     DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudyBlocks.Columns["StartTime"].FillWeight = 150;
            dgvStudyBlocks.Columns["EndTime"].FillWeight = 150;
            dgvStudyBlocks.Columns["SessionsNumber"].FillWeight = 75;
            dgvStudyBlocks.Columns["BreaksNumber"].FillWeight = 75;
            dgvStudyBlocks.Columns["DurationMinutes"].FillWeight = 85;


            
        }
        private async void frmStudyBlocksHistory_Load(object sender, EventArgs e)
        {
            Configure_DataGridView();
            Fill_DataGridView();
        }
    }
}
