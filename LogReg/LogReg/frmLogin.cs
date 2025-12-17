using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LogReg
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
          

            this.Load += new EventHandler(frmLogin_Load);
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }

        SqlConnection connection = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\tawfi\\OneDrive - American International University-Bangladesh\\Documents\\LogIn-DB.mdf\";Integrated Security=True;Connect Timeout=30");
  


        private void Home_Click_1(object sender, EventArgs e)
        {
            HomePage hp = new HomePage();
            this.Hide();
            hp.Show();
        }

        private void CheckbxShowpass_CheckedChanged_1(object sender, EventArgs e)
        {

            txtPassword.PasswordChar = CheckbxShowpass.Checked ? '\0' : '*';
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUsername.Text) && !string.IsNullOrEmpty(txtPassword.Text))
            {
                string query = "SELECT COUNT(*) FROM loginTbll WHERE username = @username AND password = @password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", txtUsername.Text);
                command.Parameters.AddWithValue("@password", txtPassword.Text);

                connection.Open();
                int count = (int)command.ExecuteScalar();
                connection.Close();

                if (count == 1)
                {
                    CustHomePage form2 = new CustHomePage(txtUsername.Text);
                    this.Hide();
                    form2.Show();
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

        private void button2_Click_1(object sender, EventArgs e)
        {

            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click_1(object sender, EventArgs e)
        {
            frmRegister frmReg = new frmRegister();
            this.Hide();
            frmReg.Show();
        }
    }
}
