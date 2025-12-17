using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LogReg
{
    public partial class CustomerForm : Form
    {
        private int _categoryId;
        private SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\tawfi\\OneDrive - American International University-Bangladesh\\Documents\\LogIn-DB.mdf\";Integrated Security=True;Connect Timeout=30;Encrypt=False");
        private SqlCommand cmd;

        public CustomerForm(int categoryId)
        {
            InitializeComponent();
            _categoryId = categoryId;
            LoadItemsByCategory(categoryId);
        }

        private void LoadItemsByCategory(int categoryId, string searchTerm = null)
        {
            DataTable dt = new DataTable();
            cmd = new SqlCommand("SELECT id, name_image, image1, price FROM table1 WHERE category = @category", conn);
            cmd.Parameters.AddWithValue("@category", categoryId);

            // If there's a search term, modify the query to include it
            if (!string.IsNullOrEmpty(searchTerm))
            {
                cmd.CommandText += " AND name_image LIKE @searchTerm";
                cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            try
            {
                conn.Open();
                da.Fill(dt);
                // Check if any items were found
                if (dt.Rows.Count == 0)
                {
                    // Show message if no items found
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        MessageBox.Show("No items found for your search in this category.");
                    }
                    return; // Exit if no items found
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading items: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            // Clear controls only if there are items to show
            flowLayoutPanel1.Controls.Clear();

            // Populate the flow layout panel with items
            foreach (DataRow row in dt.Rows)
            {
                Panel panel = new Panel
                {
                    Width = 150,
                    Height = 250,
                    Margin = new Padding(10),
                    BorderStyle = BorderStyle.None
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
                    Location = new Point(0, 110),
                    Font = new Font("MS UI Gothic", 10, FontStyle.Bold),
                };

                Label priceLabel = new Label
                {
                    Text = "Price: " + row["price"].ToString() + " BDT.",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 150,
                    Height = 20,
                    Location = new Point(0, 140),
                    Font = new Font("MS UI Gothic", 10, FontStyle.Bold),
                };

                Button addToCartButton = new Button
                {
                    Text = "Add to Cart",
                    Width = 150,
                    Height = 30,
                    Location = new Point(0, 170),
                    BackColor = Color.Orange,
                    Font = new Font("Nirmala UI", 12, FontStyle.Bold)
                };

                addToCartButton.Tag = new CartItem
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name_image"].ToString(),
                    Price = Convert.ToDecimal(row["price"]),
                    Quantity = 1,
                    Image = Image.FromStream(ms)
                };

                addToCartButton.Click += AddToCartButton_Click;

                panel.Controls.Add(pictureBox);
                panel.Controls.Add(nameLabel);
                panel.Controls.Add(priceLabel);
                panel.Controls.Add(addToCartButton);
                flowLayoutPanel1.Controls.Add(panel);
            }
        }

        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            CartItem cartItem = button.Tag as CartItem;
            if (cartItem == null) return;

            CartManager.Instance.AddToCart(cartItem);
            button.BackColor = Color.Red;
            button.Text = "Added";
        }

        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            CartForm cartForm = Application.OpenForms.OfType<CartForm>().FirstOrDefault();
            if (cartForm == null)
            {
                cartForm = new CartForm(CartManager.Instance.CurrentCartItems, this);
                cartForm.Show();
                this.Close();
            }
            else
            {
                cartForm.BringToFront();
            }
        }

        public void RevertAddToCartButton(int itemId)
        {
            foreach (Control panel in flowLayoutPanel1.Controls)
            {
                if (panel is Panel)
                {
                    foreach (Control control in panel.Controls)
                    {
                        if (control is Button button && button.Tag is CartItem cartItem && cartItem.Id == itemId)
                        {
                            button.BackColor = Color.Orange;
                            button.Text = "Add to Cart";
                            break;
                        }
                    }
                }
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
          
            HomePage hp = new HomePage();
            hp.Show();
        }

        // Event handler for searching products
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            string searchTerm = textBox1.Text.Trim();
            LoadItemsByCategory(_categoryId, searchTerm);
        }

        // Optional: Add a button to clear the search
        private void pictureBoxClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadItemsByCategory(_categoryId); // Reload all items
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustHomePage hp = new CustHomePage();
            hp.Show();
        }
    }
}
