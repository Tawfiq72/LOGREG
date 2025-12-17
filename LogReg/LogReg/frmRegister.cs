using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.Remoting.Contexts;

namespace LogReg
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
            this.Load += new EventHandler(frmLogin_Load1);
        }
        private void frmLogin_Load1(object sender, EventArgs e)
        {

            txtPassword.PasswordChar = '*';
            txtComPassword.PasswordChar = '*';
        }
        SqlConnection connection = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\tawfi\\OneDrive - American International University-Bangladesh\\Documents\\LogIn-DB.mdf\";Integrated Security=True;Connect Timeout=30");
        private void Form1_Load1(object sender, EventArgs e)
        {

        }

        private void label1_Click1(object sender, EventArgs e)
        {

        }

       
     

       
        int check(string username)
        {
            connection.Open();
            string query = "select count(*) from loginTbll where username = @username";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);
            int v = (int)command.ExecuteScalar();
            connection.Close();
            return v;
        }

     

     

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text != "" && txtPassword.Text != "" && txtComPassword.Text != "")
                {

                    if (txtPassword.Text == txtComPassword.Text)
                    {
                        int v = check(txtUsername.Text);
                        if (v != 1)
                        {
                            connection.Open();

                            SqlCommand command = new SqlCommand("insert into loginTbll values(@username, @password)", connection);
                            command.Parameters.AddWithValue("@username", txtUsername.Text);
                            command.Parameters.AddWithValue("@password", txtPassword.Text);
                            command.ExecuteNonQuery();
                            connection.Close();

                            MessageBox.Show("Registered Successfully!");

                            txtUsername.Text = "";
                            txtPassword.Text = "";
                            txtComPassword.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("The username is already taken. Please choose a different username.");
                        }
                    }
                    else
                    {

                        MessageBox.Show("Password does not match.");
                    }
                }
                else
                {
                    MessageBox.Show("All fields must be filled.");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void Home_Click_1(object sender, EventArgs e)
        {
            HomePage hp = new HomePage();
            this.Hide();
            hp.Show();

        }

        private void label6_Click(object sender, EventArgs e)
        {
            frmLogin frmLogin = new frmLogin();
            this.Hide();
            frmLogin.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtComPassword.Text = "";
        }

        private void CheckbxShowpass_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckbxShowpass.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtComPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
                txtComPassword.PasswordChar = '*';
            }
        }
    }
}
