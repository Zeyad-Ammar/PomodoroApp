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
            ctrlList.DataGridView.AutoGenerateColumns = true;
            ctrlList.DataGridView.ReadOnly = true;
            ctrlList.DataGridView.AllowUserToAddRows = false;
            ctrlList.DataGridView.AllowUserToDeleteRows = false;
            ctrlList.DataGridView.AllowUserToResizeRows = false;
            ctrlList.DataGridView.MultiSelect = false;
            ctrlList.DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            ctrlList.DataGridView.RowHeadersVisible = false;
            ctrlList.DataGridView.BorderStyle = BorderStyle.None;
            ctrlList.DataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ctrlList.DataGridView.GridColor = Color.FromArgb(235, 238, 242);

            ctrlList.DataGridView.BackgroundColor = Color.White;
            ctrlList.DataGridView.EnableHeadersVisualStyles = false;

            // Header
            ctrlList.DataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            ctrlList.DataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ctrlList.DataGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            ctrlList.DataGridView.ColumnHeadersHeight = 45;
            ctrlList.DataGridView.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            ctrlList.DataGridView.DefaultCellStyle.Font =
                new Font("Segoe UI", 11,FontStyle.Bold);

            ctrlList.DataGridView.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            ctrlList.DataGridView.DefaultCellStyle.BackColor = Color.White;

            ctrlList.DataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            ctrlList.DataGridView.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            ctrlList.DataGridView.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            ctrlList.DataGridView.RowTemplate.Height = 43;

            ctrlList.DataGridView.ColumnHeadersHeightSizeMode =
                 DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

      
        private async void Fill_DataGridView()
        {
            await ctrlList.SetCtrlInfo("Study Blocks History", StudyBlock.GetAllStudyBlocksAsync, StudyBlock.CountTotalStudyBlocks, this.Close, 14);

            if (ctrlList.DataGridView.Columns.Count == 0)
                return;



            // Column headers
            ctrlList.DataGridView.Columns["StartTime"].HeaderText = "Start Time";
            ctrlList.DataGridView.Columns["EndTime"].HeaderText = "End Time";
            ctrlList.DataGridView.Columns["SessionsNumber"].HeaderText = "Sessions";
            ctrlList.DataGridView.Columns["BreaksNumber"].HeaderText = "Breaks";
            ctrlList.DataGridView.Columns["DurationMinutes"].HeaderText = "Duration";
            // Date formatting
            ctrlList.DataGridView.Columns["StartTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            ctrlList.DataGridView.Columns["EndTime"].DefaultCellStyle.Format =
                "MMM dd, yyyy  hh:mm tt";

            ctrlList.DataGridView.Columns["DurationMinutes"]
                .DefaultCellStyle.Format = "N0";

            // Alignment
            ctrlList.DataGridView.Columns["StartTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            ctrlList.DataGridView.Columns["EndTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            ctrlList.DataGridView.Columns["SessionsNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            ctrlList.DataGridView.Columns["BreaksNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;



            // WidthsS
            ctrlList.DataGridView.AutoSizeColumnsMode =
     DataGridViewAutoSizeColumnsMode.Fill;

            ctrlList.DataGridView.Columns["StartTime"].FillWeight = 150;
            ctrlList.DataGridView.Columns["EndTime"].FillWeight = 150;
            ctrlList.DataGridView.Columns["SessionsNumber"].FillWeight = 75;
            ctrlList.DataGridView.Columns["BreaksNumber"].FillWeight = 75;
            ctrlList.DataGridView.Columns["DurationMinutes"].FillWeight = 85;


            
        }
        private void frmStudyBlocksHistory_Load(object sender, EventArgs e)
        {
            Configure_DataGridView();
            Fill_DataGridView();
        }
    }
}
