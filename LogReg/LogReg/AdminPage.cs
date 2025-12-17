using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogReg
{
    public partial class AdminPage : Form
    {
        public AdminPage()
        {
            InitializeComponent();
            this.Load += new EventHandler(AdminLogin_Load);
        }
        private void AdminLogin_Load(object sender, EventArgs e)
        {

            textBox2.PasswordChar = '*';

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CheckbxShowpass_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckbxShowpass.Checked)
            {
                textBox2.PasswordChar = '\0';

            }
            else
            {
                textBox2.PasswordChar = '*';

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text!=string.Empty && textBox2.Text!=string.Empty)
            {
                if (textBox1.Text == "Admin" && textBox2.Text == "Admin")
                {
                    MessageBox.Show("Admin Login Successful");
                    AdminHomePage adminHomePage = new AdminHomePage();
                    this.Hide();
                    adminHomePage.Show();

                }
                else
                {
                    MessageBox.Show("Error: Incorrect username or password.", "Error");
                }
            }
            else
            {
                MessageBox.Show("All fields must be filled.");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            HomePage homePage = new HomePage();
            this.Hide();
            homePage.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
