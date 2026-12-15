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
    public partial class frmAddEditMessage : Form
    {
        private EncouragementMessage _message;
        private int _messageID;
        public frmAddEditMessage(int messageID = -1)
        {
            InitializeComponent();
            _messageID = messageID;
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async Task AddMessageAsync()
        {
             EncouragementMessage.AddMessageAsync(rtbMessage.Text);
        }

        private async Task EditMessageAsync()
        {
             EncouragementMessage.EditMessageAsync(_message.ID, rtbMessage.Text);
        }
        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (_message != null)
            {
                 EditMessageAsync();
            }
            else
            {
                 AddMessageAsync();
            }
            this.Close();
        }

        private async void frmAddEditMessage_Load(object sender, EventArgs e)
        {
            if (_messageID != -1)
            {
                this._message = await EncouragementMessage.GetMessageAsync(_messageID);
            }

            if (_message != null)
            {
                lbTitle.Text = "Edit Encouragement Message";
                this.Text = "Edit Message";
                rtbMessage.Text = _message.message;
            }
            else
            {
                this.Text = "Add Message";
                lbTitle.Text = "Add Encouragement Message";
            }
        }
    }
}
