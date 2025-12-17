using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogReg
{
    public partial class PaymentForm : Form
    {
        private PictureBox selectedPictureBox = null;
        private CartForm _cartForm; // Reference to CartForm

        public PaymentForm(decimal totalPrice, CartForm cartForm)
        {
            InitializeComponent();
            totalPriceLabel.Text = $"Total Price: {totalPrice:N2} BDT";
            rocketText.Text = $" {totalPrice:N2} BDT";
            rocketText.ReadOnly = true;
            bkashTxt.Text = $" {totalPrice:N2} BDT";
            bkashTxt.ReadOnly = true;
            nagadTxt.Text = $" {totalPrice:N2} BDT";
            nagadTxt.ReadOnly = true;

            // Add Click event handlers for all PictureBoxes
            pictureBox1.Click += PictureBox_Click;
            pictureBox2.Click += PictureBox_Click;
            pictureBox3.Click += PictureBox_Click;
            pictureBox4.Click += PictureBox_Click;

            // Add Paint event handlers for custom border drawing
            pictureBox1.Paint += PictureBox_Paint;
            pictureBox2.Paint += PictureBox_Paint;
            pictureBox3.Paint += PictureBox_Paint;
            pictureBox4.Paint += PictureBox_Paint;

            // Hide all panels initially
            panel2.Hide();
            panel3.Hide();
            panel4.Hide();
            panel5.Hide();
            panel6.Hide();

            // Store the CartForm reference
            _cartForm = cartForm;
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox clickedPictureBox = sender as PictureBox;

            // Redraw the previously selected PictureBox without the red border
            if (selectedPictureBox != null)
            {
                selectedPictureBox.Invalidate(); // Forces repaint
            }

            // Update the selected PictureBox and force it to redraw
            selectedPictureBox = clickedPictureBox;
            selectedPictureBox.Invalidate();
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;

            // Draw a red border if this is the selected PictureBox
            if (pictureBox == selectedPictureBox)
            {
                int borderWidth = 1; // Width of the red border
                Color borderColor = Color.Black;
                ControlPaint.DrawBorder(e.Graphics, pictureBox.ClientRectangle, borderColor, borderWidth, ButtonBorderStyle.Solid,
                                         borderColor, borderWidth, ButtonBorderStyle.Solid,
                                         borderColor, borderWidth, ButtonBorderStyle.Solid,
                                         borderColor, borderWidth, ButtonBorderStyle.Solid);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panel2.Show();
            panel3.Hide();
            panel4.Hide();
            panel5.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            panel2.Hide();
            panel3.Show();
            panel4.Hide();
            panel5.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            panel2.Hide();
            panel3.Hide();
            panel4.Show();
            panel5.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            panel2.Hide();
            panel3.Hide();
            panel4.Hide();
            panel5.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox4.Text == string.Empty || textBox5.Text == string.Empty)
            {
                MessageBox.Show("Fill all the required fields");
            }
            else
            {
                panel6.Show();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Clear the cart in CartForm
            if (_cartForm != null)
            {
                _cartForm.ClearCart(); // Clear the cart and update the UI
            }

            // Close the PaymentForm and navigate to the home page
            this.Close();
            CustHomePage ch = new CustHomePage();
            ch.Show();
        }
    }
}
