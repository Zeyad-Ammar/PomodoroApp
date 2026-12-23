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
    public partial class ctrlLists : UserControl
    {
        public DataGridView DataGridView { get { return dgvList; } }

        private Action CloseButtonFunction;

        private int _pageNumber = 1;
        public int RowsInPage { get; set; } = 1;

        private int _totalPagesNumber;

        private Func<int, int, Task<DataTable>> LoadPageData;

        private Func<Task<int>> TotalRowsCount;
        public ctrlLists()
        {
            InitializeComponent();
           
        }

        public async Task SetCtrlInfo(string ListTitle,Func<int,int,Task<DataTable>> getPageDataMethod,Func<Task<int>> getTotalRowsOfTableMethod,Action onCloseButtonClick,int rowsInPage)
        {
            try
            {
                LoadPageData = getPageDataMethod;
                TotalRowsCount = getTotalRowsOfTableMethod;
                CloseButtonFunction = onCloseButtonClick;
                RowsInPage = rowsInPage;
                lbTitle.Text = ListTitle;

                var totalRowsInTable = await getTotalRowsOfTableMethod?.Invoke();

                var pagesNumber = totalRowsInTable / RowsInPage + (totalRowsInTable % RowsInPage != 0 ? 1 : 0);

                _totalPagesNumber = pagesNumber;

                lbTotalPages.Text = $"Of {pagesNumber} Pages";

                await GetPage(1);

            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while setting the control information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            CloseButtonFunction?.Invoke();
        }

        private async Task GetPage(int pageNumber)
        {
            try
            {
                dgvList.DataSource = await LoadPageData?.Invoke(pageNumber, RowsInPage);

                btnNext.Enabled = pageNumber != _totalPagesNumber && _totalPagesNumber != 0;
                btnPrevious.Enabled = pageNumber != 1;
                lbPage.Text = $"Page {pageNumber}";
            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while loading the page: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private async void btnNext_Click(object sender, EventArgs e)
        {
            await GetPage(++_pageNumber);
        }

        private async void btnPrevious_Click(object sender, EventArgs e)
        {
            await GetPage(--_pageNumber);
        }
    }
}
