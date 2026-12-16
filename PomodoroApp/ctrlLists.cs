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
       

        private DataTable _DataTableSource;
        private string _ListTitle;

        public DataGridView DataGridView { get; }

        public Action CloseButtonFunction;
        public ctrlLists(DataTable listData,string listTitle)
        {
            InitializeComponent();
            _DataTableSource = listData;
            _ListTitle = listTitle;
            DataGridView = dgvList;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            CloseButtonFunction?.Invoke();
        }
    }
}
