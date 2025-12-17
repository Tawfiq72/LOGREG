using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogReg
{
    public partial class CustHomePage : Form
    {
        private string username;

        public CustHomePage(string user)
        {
            InitializeComponent();
            username = user;
            InitializeCategory();
        }
        public CustHomePage()
        {
            InitializeComponent();
            
            InitializeCategory();
        }


        private void InitializeCategory()
        {
            pictureBox1.MouseEnter += PictureBox_MouseEnter;
            pictureBox1.MouseLeave += PictureBox_MouseLeave;

            pictureBox2.MouseEnter += PictureBox_MouseEnter;
            pictureBox2.MouseLeave += PictureBox_MouseLeave;

            pictureBox3.MouseEnter += PictureBox_MouseEnter;
            pictureBox3.MouseLeave += PictureBox_MouseLeave;

            pictureBox4.MouseEnter += PictureBox_MouseEnter;
            pictureBox4.MouseLeave += PictureBox_MouseLeave;
        }

        private void PictureBox_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            pb.Size = new Size(pb.Width + 10, pb.Height + 10);
            pb.BackColor = Color.LightGray;
        }

        private void PictureBox_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            pb.Size = new Size(pb.Width - 10, pb.Height - 10);
            pb.BackColor = Color.White;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenCustomerForm(1);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenCustomerForm(3);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenCustomerForm(2);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            OpenCustomerForm(4);
        }

        private void OpenCustomerForm(int categoryId)
        {
            this.Hide();
            CustomerForm cf = new CustomerForm(categoryId);
            cf.Show();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            UserInfo ui = new UserInfo(username);
            ui.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
            HomePage hp= new HomePage();
            hp.Show();
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            HomePage homePage = new HomePage();
                homePage.Show();
        }
    }
}
