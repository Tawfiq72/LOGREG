using System;
using System.Windows.Forms;

namespace LogReg
{
    public partial class UserInfo : Form
    {
        private string _username;

        public UserInfo(string username)
        {
            InitializeComponent();
            _username = username;  // Save the username for future use
            label1.Text = "Username: " + _username;  // Display the username in label1
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UserInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
