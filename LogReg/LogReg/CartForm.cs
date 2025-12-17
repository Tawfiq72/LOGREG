using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LogReg
{
    public partial class CartForm : Form
    {
        private List<CartItem> cartItems;
        private CustomerForm _customerForm;

        public CartForm(List<CartItem> cartItems, CustomerForm customerForm)
        {
            InitializeComponent();
            this.cartItems = cartItems;
            this._customerForm = customerForm;

            
            InitializeDataGridView();
            UpdateCartUI();
        }

        private void InitializeDataGridView()
        {
            
            dataGridView1.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Image",
                HeaderText = "Image",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 55,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Name",
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 9, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Price",
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            
            AddButtonColumns();

            
            dataGridView1.RowTemplate.Height = 150;
            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;
        }

        private void AddButtonColumns()
        {
            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "MinusButton",
                HeaderText = "",
                Text = "-",
                UseColumnTextForButtonValue = true,
                Width = 25,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                ValueType = typeof(int),
                Width = 80,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "PlusButton",
                HeaderText = "",
                Text = "+",
                UseColumnTextForButtonValue = true,
                Width = 25,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "RemoveButton",
                HeaderText = "",
                Text = "Remove",
                UseColumnTextForButtonValue = true,
                Width = 70,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("MS UI Gothic,", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }

            });
        }

        private void UpdateCartUI()
        {
            dataGridView1.Rows.Clear();

            if (cartItems.Count == 0)
            {
                
                totalPriceLabel.Text = "Your cart is empty.";
                return;
            }

            foreach (var item in cartItems)
            {
                dataGridView1.Rows.Add(item.Image, item.Id, item.Name, item.Price, "-", item.Quantity, "+", "Remove");
            }
            UpdateTotalPrice();
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == dataGridView1.Columns["MinusButton"].Index)
                {
                    UpdateQuantity(e.RowIndex, -1);
                }
                else if (e.ColumnIndex == dataGridView1.Columns["PlusButton"].Index)
                {
                    UpdateQuantity(e.RowIndex, 1);
                }
                else if (e.ColumnIndex == dataGridView1.Columns["RemoveButton"].Index)
                {
                    RemoveItemFromCart(e.RowIndex);
                }
            }
        }

        private void UpdateQuantity(int rowIndex, int change)
        {
            var currentQuantity = Convert.ToInt32(dataGridView1.Rows[rowIndex].Cells["Quantity"].Value);
            var newQuantity = Math.Max(0, currentQuantity + change);
            dataGridView1.Rows[rowIndex].Cells["Quantity"].Value = newQuantity;

            cartItems[rowIndex].Quantity = newQuantity;
            UpdateTotalPrice();
        }

        private void RemoveItemFromCart(int rowIndex)
        {
            var itemToRemove = cartItems[rowIndex];
            cartItems.RemoveAt(rowIndex);
            _customerForm.RevertAddToCartButton(itemToRemove.Id);
            UpdateCartUI();
        }

        private void DataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void UpdateTotalPrice()
        {
            decimal totalPrice = cartItems.Sum(item => item.Price * item.Quantity);
            totalPriceLabel.Text = $"Total Price: {totalPrice:N2} BDT";
        }

        private void placeOrderButton_Click_1(object sender, EventArgs e)
        {
            decimal totalPrice = cartItems.Sum(item => item.Price * item.Quantity);
            PaymentForm paymentForm = new PaymentForm(totalPrice, this); 
            paymentForm.ShowDialog();
        }

        public void ClearCart()
        {
            cartItems.Clear();
            UpdateCartUI(); 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

            CustHomePage ch = new CustHomePage();
            ch.Show();
        }
    }

    public class CartItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Image Image { get; set; }
    }
}
