using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LogReg
{
    public partial class GadgetDesignForm : Form
    {
        private SqlConnection connection;

        public GadgetDesignForm()
        {
            InitializeComponent();
            connection = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\tawfi\\OneDrive - American International University-Bangladesh\\Documents\\LogIn-DB.mdf;Integrated Security=True;Connect Timeout=30");
            LoadItemsByCategory(1);  
        }

        private void LoadItemsByCategory(int categoryId)
        {
            flowLayoutPanel1.Controls.Clear();
            SqlCommand cmd = new SqlCommand("SELECT id, name_image, image1, price FROM table1 WHERE category = @category", connection);
            cmd.Parameters.AddWithValue("@category", categoryId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            try
            {
                connection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading items: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            foreach (DataRow row in dt.Rows)
            {
                
                Panel panel = new Panel
                {
                    Width = 150,
                    Height = 200,
                    Margin = new Padding(10),
                    BorderStyle = BorderStyle.FixedSingle
                };

                
                PictureBox pictureBox = new PictureBox
                {
                    Width = 150,
                    Height = 100,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Location = new Point(0, 0)
                };

                byte[] img = (byte[])row["image1"];
                MemoryStream ms = new MemoryStream(img);
                pictureBox.Image = Image.FromStream(ms);

                
                Label nameLabel = new Label
                {
                    Text = row["name_image"].ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 150,
                    Height = 30,
                    Location = new Point(0, 110)
                };

                
                Label priceLabel = new Label
                {
                    Text = "Price: " + row["price"].ToString() + " BDT.",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 150,
                    Height = 20,
                    Location = new Point(0, 140)
                };

                panel.Controls.Add(pictureBox);
                panel.Controls.Add(nameLabel);
                panel.Controls.Add(priceLabel);

                flowLayoutPanel1.Controls.Add(panel);
            }
        }
    }
}