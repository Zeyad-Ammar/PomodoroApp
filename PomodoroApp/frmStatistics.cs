using BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PomodoroApp
{
    public partial class frmStatistics : Form
    {

        private Statistics _statistics;
        public frmStatistics()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateStatistics()
        {
            lbTotalTimeOfStudyingValue.Text = _statistics.totalTimeStudying.ToString();

            lbTotalSessionsValue.Text = _statistics.totalSessions.ToString();
            lbMaxSessionTimeValue.Text = _statistics.maxSessionTime.ToString();
            lbAvgSessionTimeValue.Text = _statistics.avgSessionTime.ToString();
            lbMinSessionTimeValue.Text = _statistics.minSessionTime.ToString();

            lbTotalShortBreaksValue.Text = _statistics.totalShortBreaks.ToString();
            lbMaxShortBreakTimeValue.Text = _statistics.maxShortBreaksTime.ToString();
            lbAvgShortBreakTimeValue.Text = _statistics.avgShortBreaksTime.ToString();
            lbMinShortBreakTimeValue.Text = _statistics.minShortBreaksTime.ToString();

            lbTotalLongBreaksValue.Text = _statistics.totalLongBreaks.ToString();
            lbMaxLongBreaksTimeValue.Text = _statistics.maxLongBreaksTime.ToString();
            lbAvgLongBreakTimeValue.Text = _statistics.avgLongBreaksTime.ToString();
            lbMinLongBreakTimeValue.Text = _statistics.minLongBreaksTime.ToString();

            lbTotalStudyBlocksValue.Text = _statistics.totalStudyBlocks.ToString();
            lbMaxSessionsInStudyBlockValue.Text = _statistics.maxSessionsInStudyBlock.ToString();
            lbAvgSessionsPerStudyBlockValue.Text = _statistics.avgSessionsPerStudyBlock.ToString();
            lbMinSessionsInStudyBlockValue.Text = _statistics.minSessionsInStudyBlock.ToString();

        }
        private void SetDateTimePickerMinMax()
        {
            if (_statistics.fromDate == null)
                dtpFromDate.Value = _statistics.minDate;
            if (_statistics.toDate == null)
                dtpToDate.Value = DateTime.Now;


            dtpFromDate.MinDate =  _statistics.minDate;
            dtpToDate.MinDate = dtpFromDate.Value;
            dtpToDate.MaxDate = DateTime.Now;
            dtpFromDate.MaxDate = dtpToDate.Value;
        }
        private async void UpdateUIAsync(DateTime? fromDate=null,DateTime? toDate=null)
        {
            try
            {
                _statistics = await Statistics.GetStatisticsDashboardDataAsync(fromDate, toDate);

                SetDateTimePickerMinMax();
                UpdateStatistics();
            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while Geting The  the Statistics: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            dtpToDate.MinDate =dtpFromDate.Value;
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            if(dtpFromDate.MinDate>dtpToDate.Value)
                dtpFromDate.Value=dtpToDate.Value;
            dtpFromDate.MaxDate=dtpToDate.Value;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
             UpdateUIAsync(dtpFromDate.Value, dtpToDate.Value);
        }

        private void btnStudyBlocksHistory_Click(object sender, EventArgs e)
        {
            frmStudyBlocksHistory frmStudyBlocksHistory = new frmStudyBlocksHistory();

            frmStudyBlocksHistory.ShowDialog();
        }

        private  void frmStatistics_ShownAsync(object sender, EventArgs e)
        {
             UpdateUIAsync();
        }

        private void btnSessionsHistory_Click(object sender, EventArgs e)
        {
            frmStudySessionsHistory frmStudySessionsHistory = new frmStudySessionsHistory();
            frmStudySessionsHistory.ShowDialog();
        }

        private  void btnBreaksHistory_Click(object sender, EventArgs e)
        {
            
            var frmBreaksHistory= new frmBreaksHistory();
            frmBreaksHistory.ShowDialog();

        }
    }
}
