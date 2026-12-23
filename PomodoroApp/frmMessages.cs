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
    public partial class frmMessages : Form
    {
        private DataTable messages;
        public frmMessages()
        {
            InitializeComponent();

        }



        private void Configure_DataGridView()
        {
            dgvMessages.AutoGenerateColumns = true;
            dgvMessages.ReadOnly = true;
            dgvMessages.AllowUserToAddRows = false;
            dgvMessages.AllowUserToDeleteRows = false;
            dgvMessages.AllowUserToResizeRows = false;
            dgvMessages.MultiSelect = false;
            dgvMessages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

           dgvMessages.RowHeadersVisible = false;
           dgvMessages.BorderStyle = BorderStyle.None;
           dgvMessages.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
           dgvMessages.GridColor = Color.FromArgb(235, 238, 242);

            dgvMessages.BackgroundColor = Color.White;
            dgvMessages.EnableHeadersVisualStyles = false;

            // Header
            dgvMessages.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvMessages.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMessages.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            dgvMessages.ColumnHeadersHeight = 45;
            dgvMessages.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            dgvMessages.DefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvMessages.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvMessages.DefaultCellStyle.BackColor = Color.White;

            dgvMessages.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvMessages.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvMessages.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvMessages.RowTemplate.Height = 43;

            dgvMessages.ColumnHeadersHeightSizeMode =
                 DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

        private async void Fill_DataGridView()
        {
            try
            {
                messages = await EncouragementMessage.GetAllMessagesAsync();
            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while Load the Messages: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dgvMessages.DataSource = messages;

            if (dgvMessages.Columns.Count == 0)
                return;

            // Hidden columns
            dgvMessages.Columns["ID"].Visible = false;

            // Column headers
            dgvMessages.Columns["Message"].HeaderText = "Encouragement Message";
            dgvMessages.Columns["AddedTime"].HeaderText = "Add Date";
            dgvMessages.Columns["EditTime"].HeaderText = "Edit Date";

            // Date formatting
            dgvMessages.Columns["AddedTime"].DefaultCellStyle.Format =
                "dd MMM yyyy";

            dgvMessages.Columns["EditTime"].DefaultCellStyle.Format =
                "dd MMM yyyy";

            // Alignment
            dgvMessages.Columns["Message"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvMessages.Columns["AddedTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvMessages.Columns["EditTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Column widths
            dgvMessages.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMessages.Columns["Message"].FillWeight = 80;
            dgvMessages.Columns["AddedTime"].FillWeight = 10;
            dgvMessages.Columns["EditTime"].FillWeight = 10;
        }

        private void Messages_Load(object sender, EventArgs e)
        {
            Configure_DataGridView();
            Fill_DataGridView();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddMessage_Click(object sender, EventArgs e)
        {

            frmAddEditMessage frmAddEditMessage = new frmAddEditMessage();
            frmAddEditMessage.ShowDialog();

            Fill_DataGridView();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int messageID = (int)dgvMessages.SelectedRows[0].Cells[0].Value;
            frmAddEditMessage frmAddEditMessage =new frmAddEditMessage(messageID);
            frmAddEditMessage.ShowDialog();

            Fill_DataGridView();
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                int messageID = (int)dgvMessages.SelectedRows[0].Cells[0].Value;

                if (MessageBox.Show("Are you sure to delete this message?", "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    await EncouragementMessage.DeleteMessageAsync(messageID);
                }

                Fill_DataGridView();
            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while deleting the message: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
