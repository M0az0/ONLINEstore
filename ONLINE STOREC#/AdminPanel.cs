using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleStore
{
    public class AdminPanel : Form
    {
        private List<Product> products;
        private ListBox listProducts;
        private TextBox txtName;
        private TextBox txtPrice;
        private NumericUpDown numStock;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClose;
        private int selectedProductId;

        public AdminPanel(List<Product> productList)
        {
            products = productList;
            selectedProductId = -1;
            InitializeUI();
            LoadProducts();
        }

        private void InitializeUI()
        {
            this.Text = "🔧 Admin Panel - لوحة تحكم الأدمن";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.BackColor = Color.FromArgb(156, 39, 176);
            this.Controls.Add(panelHeader);

            Label lblTitle = new Label();
            lblTitle.Text = "🔧 Admin Control Panel";
            lblTitle.Font = new Font("Arial", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;
            panelHeader.Controls.Add(lblTitle);

            Label lblProducts = new Label();
            lblProducts.Text = "📦 Current Products - المنتجات الحالية";
            lblProducts.Font = new Font("Arial", 12, FontStyle.Bold);
            lblProducts.Location = new Point(20, 90);
            lblProducts.Size = new Size(400, 25);
            lblProducts.ForeColor = Color.FromArgb(156, 39, 176);
            this.Controls.Add(lblProducts);

            listProducts = new ListBox();
            listProducts.Location = new Point(20, 120);
            listProducts.Size = new Size(400, 380);
            listProducts.Font = new Font("Courier New", 10);
            listProducts.BackColor = Color.FromArgb(250, 250, 250);
            listProducts.SelectedIndexChanged += ListProducts_SelectedIndexChanged;
            this.Controls.Add(listProducts);

            Panel panelForm = new Panel();
            panelForm.Location = new Point(440, 90);
            panelForm.Size = new Size(430, 410);
            panelForm.BackColor = Color.FromArgb(245, 245, 245);
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForm);

            Label lblFormTitle = new Label();
            lblFormTitle.Text = "➕ Add / Edit Product";
            lblFormTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblFormTitle.Location = new Point(15, 15);
            lblFormTitle.Size = new Size(400, 30);
            lblFormTitle.ForeColor = Color.FromArgb(156, 39, 176);
            panelForm.Controls.Add(lblFormTitle);

            Label lblName = new Label();
            lblName.Text = "Product Name - اسم المنتج:";
            lblName.Location = new Point(15, 60);
            lblName.Size = new Size(400, 25);
            lblName.Font = new Font("Arial", 10, FontStyle.Bold);
            panelForm.Controls.Add(lblName);

            txtName = new TextBox();
            txtName.Location = new Point(15, 90);
            txtName.Size = new Size(400, 30);
            txtName.Font = new Font("Arial", 12);
            panelForm.Controls.Add(txtName);

            Label lblPrice = new Label();
            lblPrice.Text = "Price ($) - السعر:";
            lblPrice.Location = new Point(15, 140);
            lblPrice.Size = new Size(400, 25);
            lblPrice.Font = new Font("Arial", 10, FontStyle.Bold);
            panelForm.Controls.Add(lblPrice);

            txtPrice = new TextBox();
            txtPrice.Location = new Point(15, 170);
            txtPrice.Size = new Size(400, 30);
            txtPrice.Font = new Font("Arial", 12);
            panelForm.Controls.Add(txtPrice);

            Label lblStock = new Label();
            lblStock.Text = "Stock Quantity - الكمية:";
            lblStock.Location = new Point(15, 220);
            lblStock.Size = new Size(400, 25);
            lblStock.Font = new Font("Arial", 10, FontStyle.Bold);
            panelForm.Controls.Add(lblStock);

            numStock = new NumericUpDown();
            numStock.Location = new Point(15, 250);
            numStock.Size = new Size(400, 30);
            numStock.Font = new Font("Arial", 12);
            numStock.Minimum = 0;
            numStock.Maximum = 10000;
            numStock.Value = 0;
            panelForm.Controls.Add(numStock);

            btnAdd = new Button();
            btnAdd.Text = "➕ Add Product";
            btnAdd.Location = new Point(15, 300);
            btnAdd.Size = new Size(195, 45);
            btnAdd.BackColor = Color.FromArgb(76, 175, 80);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Arial", 11, FontStyle.Bold);
            btnAdd.Click += BtnAdd_Click;
            panelForm.Controls.Add(btnAdd);

            btnUpdate = new Button();
            btnUpdate.Text = "✏️ Update";
            btnUpdate.Location = new Point(220, 300);
            btnUpdate.Size = new Size(195, 45);
            btnUpdate.BackColor = Color.FromArgb(33, 150, 243);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Arial", 11, FontStyle.Bold);
            btnUpdate.Click += BtnUpdate_Click;
            btnUpdate.Enabled = false;
            panelForm.Controls.Add(btnUpdate);

            btnDelete = new Button();
            btnDelete.Text = "🗑️ Delete Product";
            btnDelete.Location = new Point(15, 355);
            btnDelete.Size = new Size(400, 45);
            btnDelete.BackColor = Color.FromArgb(244, 67, 54);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Arial", 11, FontStyle.Bold);
            btnDelete.Click += BtnDelete_Click;
            btnDelete.Enabled = false;
            panelForm.Controls.Add(btnDelete);

            btnClose = new Button();
            btnClose.Text = "✖ Close";
            btnClose.Location = new Point(440, 510);
            btnClose.Size = new Size(430, 45);
            btnClose.BackColor = Color.Gray;
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClose.Click += BtnClose_Click;
            this.Controls.Add(btnClose);
        }

        private void LoadProducts()
        {
            listProducts.Items.Clear();
            foreach (Product p in products)
            {
                listProducts.Items.Add(p.ToString());
            }
        }

        private void ListProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listProducts.SelectedIndex >= 0)
            {
                Product selected = products[listProducts.SelectedIndex];
                selectedProductId = selected.Id;
                txtName.Text = selected.Name;
                txtPrice.Text = selected.Price.ToString();
                numStock.Value = selected.Stock;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter product name!\nالرجاء إدخال اسم المنتج!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Please enter valid price!\nالرجاء إدخال سعر صحيح!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int newId = 1;
            if (products.Count > 0)
            {
                foreach (Product p in products)
                {
                    if (p.Id >= newId) newId = p.Id + 1;
                }
            }
            Product newProduct = new Product(newId, txtName.Text, price, (int)numStock.Value);
            products.Add(newProduct);
            LoadProducts();
            ClearForm();
            MessageBox.Show("✓ Product added successfully!\nتمت إضافة المنتج بنجاح!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) return;
            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Please enter valid price!\nالرجاء إدخال سعر صحيح!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (Product p in products)
            {
                if (p.Id == selectedProductId)
                {
                    p.Name = txtName.Text;
                    p.Price = price;
                    p.Stock = (int)numStock.Value;
                    break;
                }
            }
            LoadProducts();
            ClearForm();
            MessageBox.Show("✓ Product updated successfully!\nتم تحديث المنتج بنجاح!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) return;
            var result = MessageBox.Show("Are you sure you want to delete this product?\nهل تريد حذف هذا المنتج؟", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                for (int i = 0; i < products.Count; i++)
                {
                    if (products[i].Id == selectedProductId)
                    {
                        products.RemoveAt(i);
                        break;
                    }
                }
                LoadProducts();
                ClearForm();
                MessageBox.Show("✓ Product deleted successfully!\nتم حذف المنتج بنجاح!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPrice.Clear();
            numStock.Value = 0;
            selectedProductId = -1;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            listProducts.ClearSelected();
        }
    }
}