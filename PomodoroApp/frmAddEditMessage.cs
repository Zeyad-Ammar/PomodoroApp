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

        private async void AddMessage()
        {
            try
            {

                await EncouragementMessage.AddMessageAsync(rtbMessage.Text);

            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while adding the message: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void EditMessage()
        {
            try
            {
                await EncouragementMessage.EditMessageAsync(_message.ID, rtbMessage.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while editing the message: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (_message != null)
            {
                 EditMessage();
            }
            else
            {
                 AddMessage();
            }
            this.Close();
        }

        private async void frmAddEditMessage_LoadAsync(object sender, EventArgs e)
        {
            try
            {
                if (_messageID != -1)
                {

                    this._message = await EncouragementMessage.GetMessageAsync(_messageID);
                    lbTitle.Text = "Edit Encouragement Message";
                    this.Text = "Edit Message";
                    rtbMessage.Text = _message.message;

                }
                else
                {
                    this.Text = "Add Message";
                    lbTitle.Text = "Add Encouragement Message";
                }

            }catch(Exception ex)
            {
                MessageBox.Show("An error occurred while loading the message: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
