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

        private void SetUI(DateTime? fromDate=null,DateTime? toDate=null)
        {

            _statistics = Statistics.GetStatisticsDashboardData(fromDate,toDate);

          

            if(fromDate==null)
                dtpFromDate.Value= _statistics.minDate;
            if(toDate==null)
                dtpToDate.Value = DateTime.Now;


            dtpFromDate.MinDate = dtpToDate.MinDate = _statistics.minDate;
            dtpToDate.MaxDate = dtpFromDate.MaxDate = DateTime.Now;

            lbTotalTimeOfStudyingValue.Text = _statistics.totalTimeStudying.ToString();

            lbTotalSessionsValue.Text = _statistics.totalSessions.ToString();
            lbMaxSessionTimeValue.Text = _statistics.maxSessionTime.ToString();
            lbAvgSessionTimeValue.Text= _statistics.avgSessionTime.ToString();
            lbMinSessionTimeValue.Text= _statistics.minSessionTime.ToString();

            lbTotalShortBreaksValue.Text = _statistics.totalShortBreaks.ToString();
            lbMaxShortBreakTimeValue.Text= _statistics.maxShortBreaksTime.ToString();
            lbAvgShortBreakTimeValue.Text= _statistics.avgShortBreaksTime.ToString();
            lbMinShortBreakTimeValue.Text= _statistics.minShortBreaksTime.ToString();

            lbTotalLongBreaksValue.Text= _statistics.totalLongBreaks.ToString();
            lbMaxLongBreaksTimeValue.Text= _statistics.maxLongBreaksTime.ToString();
            lbAvgLongBreakTimeValue.Text= _statistics.avgLongBreaksTime.ToString();
            lbMinLongBreakTimeValue.Text= _statistics.minLongBreaksTime.ToString();

            lbTotalStudyBlocksValue.Text= _statistics.totalStudyBlocks.ToString();
            lbMaxSessionsInStudyBlockValue.Text= _statistics.maxSessionsInStudyBlock.ToString();
            lbAvgSessionsPerStudyBlockValue.Text=_statistics.avgSessionsPerStudyBlock.ToString();
            lbMinSessionsInStudyBlockValue.Text= _statistics.minSessionsInStudyBlock.ToString();




        }
        private void frmStatistics_Load(object sender, EventArgs e)
        {
            SetUI();



        }

       

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            dtpToDate.MinDate =dtpFromDate.Value;
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            dtpFromDate.MaxDate=dtpToDate.Value;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            SetUI(dtpFromDate.Value, dtpToDate.Value);
        }

        private void btnStudyBlocksHistory_Click(object sender, EventArgs e)
        {
            frmStudyBlocksHistory frmStudyBlocksHistory = new frmStudyBlocksHistory();

            frmStudyBlocksHistory.Show();
        }
    }
}
