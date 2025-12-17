using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LogReg
{
    public partial class AdminHomePage : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\tawfi\\OneDrive - American International University-Bangladesh\\Documents\\LogIn-DB.mdf\";Integrated Security=True;Connect Timeout=30;Encrypt=False");
        SqlCommand cmd;

        public AdminHomePage()
        {
            InitializeComponent();
            LoadCategories();
            load_data();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // InsertInitialCategories();
        }

        private void LoadCategories()
        {
            categoryComboBox.Items.Clear();

            cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM Category", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            categoryComboBox.DisplayMember = "CategoryName";
            categoryComboBox.ValueMember = "CategoryID";
            categoryComboBox.DataSource = dt;

            if (categoryComboBox.Items.Count > 0)
            {
                categoryComboBox.SelectedIndex = 0;
            }
        }

        private void load_data(string searchTerm = "")
        {
            flowLayoutPanel1.Controls.Clear();

            
            string query = "SELECT id, name_image, image1, price, category FROM table1";

            
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " WHERE id = @searchTerm OR name_image LIKE @nameSearchTerm";
            }

            cmd = new SqlCommand(query, conn);

            // Add parameters for both ID and name search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                if (int.TryParse(searchTerm, out int id))
                {
                    // If searchTerm is a number, treat it as an ID
                    cmd.Parameters.AddWithValue("@searchTerm", id);
                }
                else
                {
                    // Otherwise, search by name (case-insensitive)
                    cmd.Parameters.AddWithValue("@searchTerm", DBNull.Value);  // No ID match
                }
                cmd.Parameters.AddWithValue("@nameSearchTerm", "%" + searchTerm + "%");
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                // Create a panel for each item
                Panel panel = new Panel
                {
                    Width = 150,
                    Height = 250,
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
                    Location = new Point(0, 150)
                };

                Label categoryLabel = new Label
                {
                    Text = "Category: " + row["category"].ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 150,
                    Height = 20,
                    Location = new Point(0, 180)
                };

                Label idLabel = new Label
                {
                    Text = "ID: " + row["id"].ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 150,
                    Height = 20,
                    Location = new Point(0, 200)
                };

                panel.Controls.Add(pictureBox);
                panel.Controls.Add(nameLabel);
                panel.Controls.Add(priceLabel);
                panel.Controls.Add(categoryLabel);
                panel.Controls.Add(idLabel);

                panel.Click += (s, e) =>
                {
                    textBox1.Text = row["name_image"].ToString();
                    priceTextBox.Text = row["price"].ToString();
                    idTextBox.Text = row["id"].ToString();
                    categoryComboBox.SelectedItem = row["category"].ToString();
                    pictureBox1.Image = Image.FromStream(new MemoryStream(img));
                };

                flowLayoutPanel1.Controls.Add(panel);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Select image (.JPG; *.png; *.Gif)|.JPG; *.png; *.Gif";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idTextBox.Text) || string.IsNullOrEmpty(priceTextBox.Text) || categoryComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter ID, price, and select a category.");
                return;
            }

            cmd = new SqlCommand("Insert Into table1(id, name_image, image1, price, category) Values(@id, @name_image, @image1, @price, @category)", conn);

            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));
            cmd.Parameters.AddWithValue("@name_image", textBox1.Text);

            MemoryStream memstr = new MemoryStream();
            pictureBox1.Image.Save(memstr, pictureBox1.Image.RawFormat);
            cmd.Parameters.AddWithValue("@image1", memstr.ToArray());
            cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(priceTextBox.Text));
            cmd.Parameters.AddWithValue("@category", categoryComboBox.SelectedValue);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Data Inserted Successfully");
            load_data();
            textBox1.Text = "";
            idTextBox.Text = "";
            priceTextBox.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idTextBox.Text))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            cmd = new SqlCommand("Update table1 Set name_image = @name_image, image1 = @image1, price = @price, category = @category Where id = @id", conn);

            cmd.Parameters.AddWithValue("@name_image", textBox1.Text);

            MemoryStream memstr = new MemoryStream();
            pictureBox1.Image.Save(memstr, pictureBox1.Image.RawFormat);
            cmd.Parameters.AddWithValue("@image1", memstr.ToArray());

            if (!decimal.TryParse(priceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Invalid price format.");
                return;
            }
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@category", categoryComboBox.SelectedValue);
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));

            try
            {
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Product updated successfully!");
                }
                else
                {
                    MessageBox.Show("No product found with the given ID.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            load_data();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idTextBox.Text))
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            cmd = new SqlCommand("Delete from table1 where id = @id", conn);
            cmd.Parameters.AddWithValue("id", Convert.ToInt32(idTextBox.Text));

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            load_data();

            pictureBox1.Image = null;
            textBox1.Text = "";
            priceTextBox.Text = "";
            idTextBox.Text = "";
            pictureBox1.Image = null;
        }

       

        private void categoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string searchTerm = searchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }

            load_data(searchTerm);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            AdminHomePage ah=new AdminHomePage();
            ah.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
            HomePage hp=new HomePage();
            hp.Show();
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
