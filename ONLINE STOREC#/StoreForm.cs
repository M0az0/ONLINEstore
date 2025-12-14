using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleStore
{
    public class StoreForm : Form
    {
        private List<Product> products;
        private List<CartItem> cart;
        private List<User> users;
        private string currentUser;
        private bool isAdmin;
        private Panel panelTop;
        private Label lblTitle, lblUser, lblProductsTitle, lblCartTitle, lblTotal;
        private Button btnLogin, btnRegister, btnAdminPanel, btnAddToCart, btnCheckout, btnClearCart;
        private ListBox listProducts, listCart;
        private NumericUpDown numQuantity;

        public StoreForm()
        {
            InitializeData();
            InitializeUI();
        }

        private void InitializeData()
        {
            products = new List<Product>();
            cart = new List<CartItem>();
            users = new List<User>();
            currentUser = "Guest";
            isAdmin = false;
            users.Add(new User("admin", "admin123", true));
            users.Add(new User("user", "user123", false));
            products.Add(new Product(1, "Laptop Dell", 1299.99, 10));
            products.Add(new Product(2, "iPhone 15", 999.99, 15));
            products.Add(new Product(3, "Samsung TV", 699.99, 8));
            products.Add(new Product(4, "Headphones", 299.99, 20));
            products.Add(new Product(5, "Office Chair", 249.99, 12));
            products.Add(new Product(6, "Gaming Mouse", 79.99, 25));
            products.Add(new Product(7, "Keyboard", 149.99, 18));
            products.Add(new Product(8, "Monitor 27\"", 399.99, 10));
        }

        private void InitializeUI()
        {
            this.Text = "🛒 Simple Store - متجر بسيط";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            panelTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(33, 150, 243) };
            this.Controls.Add(panelTop);

            lblTitle = new Label { Text = "🛒 Simple Online Store", Font = new Font("Arial", 22, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 20), AutoSize = true };
            panelTop.Controls.Add(lblTitle);

            lblUser = new Label { Text = "👤 Guest", Font = new Font("Arial", 12), ForeColor = Color.White, Location = new Point(550, 25), Size = new Size(150, 30) };
            panelTop.Controls.Add(lblUser);

            btnAdminPanel = new Button { Text = "🔧 Admin", Location = new Point(710, 20), Size = new Size(85, 40), BackColor = Color.FromArgb(156, 39, 176), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 10, FontStyle.Bold), Visible = false };
            btnAdminPanel.Click += BtnAdminPanel_Click;
            panelTop.Controls.Add(btnAdminPanel);

            btnRegister = new Button { Text = "📝 Register", Location = new Point(805, 20), Size = new Size(85, 40), BackColor = Color.FromArgb(255, 152, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 9, FontStyle.Bold) };
            btnRegister.Click += BtnRegister_Click;
            panelTop.Controls.Add(btnRegister);

            btnLogin = new Button { Text = "Login", Location = new Point(900, 20), Size = new Size(70, 40), BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnLogin.Click += BtnLogin_Click;
            panelTop.Controls.Add(btnLogin);

            lblProductsTitle = new Label { Text = "📦 Available Products - المنتجات المتاحة", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(20, 100), Size = new Size(450, 30), ForeColor = Color.FromArgb(33, 150, 243) };
            this.Controls.Add(lblProductsTitle);

            listProducts = new ListBox { Location = new Point(20, 140), Size = new Size(450, 350), Font = new Font("Courier New", 10), BackColor = Color.FromArgb(250, 250, 250) };
            this.Controls.Add(listProducts);

            LoadProducts();

            Label lblQty = new Label { Text = "Quantity:", Location = new Point(20, 505), Size = new Size(80, 25), Font = new Font("Arial", 10, FontStyle.Bold) };
            this.Controls.Add(lblQty);

            numQuantity = new NumericUpDown { Location = new Point(110, 502), Size = new Size(70, 30), Font = new Font("Arial", 12), Minimum = 1, Maximum = 100, Value = 1 };
            this.Controls.Add(numQuantity);

            btnAddToCart = new Button { Text = "🛒 Add to Cart", Location = new Point(200, 500), Size = new Size(270, 40), BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnAddToCart.Click += BtnAddToCart_Click;
            this.Controls.Add(btnAddToCart);

            lblCartTitle = new Label { Text = "🛒 Shopping Cart - سلة التسوق", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(510, 100), Size = new Size(450, 30), ForeColor = Color.FromArgb(255, 152, 0) };
            this.Controls.Add(lblCartTitle);

            listCart = new ListBox { Location = new Point(510, 140), Size = new Size(450, 300), Font = new Font("Courier New", 10), BackColor = Color.FromArgb(255, 250, 240) };
            this.Controls.Add(listCart);

            lblTotal = new Label { Text = "💰 Total: $0.00", Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(510, 450), Size = new Size(450, 35), ForeColor = Color.FromArgb(76, 175, 80), TextAlign = ContentAlignment.MiddleRight };
            this.Controls.Add(lblTotal);

            btnCheckout = new Button { Text = "✓ Checkout", Location = new Point(510, 500), Size = new Size(220, 40), BackColor = Color.FromArgb(33, 150, 243), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnCheckout.Click += BtnCheckout_Click;
            this.Controls.Add(btnCheckout);

            btnClearCart = new Button { Text = "🗑️ Clear", Location = new Point(740, 500), Size = new Size(220, 40), BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnClearCart.Click += BtnClearCart_Click;
            this.Controls.Add(btnClearCart);

            // تعطيل أزرار السلة للضيف
            UpdateCartButtonsVisibility();
        }

        private void UpdateCartButtonsVisibility()
        {
            bool isLoggedIn = (currentUser != "Guest");
            btnAddToCart.Enabled = isLoggedIn;
            btnCheckout.Enabled = isLoggedIn;
            btnClearCart.Enabled = isLoggedIn;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            Form f = new Form { Text = "📝 Register New Account - إنشاء حساب جديد", Size = new Size(400, 350), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White };
            Label lbl1 = new Label { Text = "Create New Account", Location = new Point(20, 20), Size = new Size(350, 30), Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.FromArgb(255, 152, 0) };
            f.Controls.Add(lbl1);
            Label lbl2 = new Label { Text = "Username - اسم المستخدم:", Location = new Point(20, 65), Size = new Size(350, 25), Font = new Font("Arial", 11) };
            f.Controls.Add(lbl2);
            TextBox txt1 = new TextBox { Location = new Point(20, 95), Size = new Size(340, 30), Font = new Font("Arial", 12) };
            f.Controls.Add(txt1);
            Label lbl3 = new Label { Text = "Password - كلمة المرور:", Location = new Point(20, 140), Size = new Size(350, 25), Font = new Font("Arial", 11) };
            f.Controls.Add(lbl3);
            TextBox txt2 = new TextBox { Location = new Point(20, 170), Size = new Size(340, 30), Font = new Font("Arial", 12), PasswordChar = '●' };
            f.Controls.Add(txt2);
            Label lbl4 = new Label { Text = "Confirm Password - تأكيد كلمة المرور:", Location = new Point(20, 215), Size = new Size(350, 25), Font = new Font("Arial", 11) };
            f.Controls.Add(lbl4);
            TextBox txt3 = new TextBox { Location = new Point(20, 245), Size = new Size(340, 30), Font = new Font("Arial", 12), PasswordChar = '●' };
            f.Controls.Add(txt3);
            Button btn1 = new Button { Text = "✓ Create Account", Location = new Point(20, 290), Size = new Size(160, 40), BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 11, FontStyle.Bold), DialogResult = DialogResult.OK };
            f.Controls.Add(btn1);
            Button btn2 = new Button { Text = "✖ Cancel", Location = new Point(200, 290), Size = new Size(160, 40), BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 11, FontStyle.Bold), DialogResult = DialogResult.Cancel };
            f.Controls.Add(btn2);
            f.AcceptButton = btn1;
            f.CancelButton = btn2;

            if (f.ShowDialog() == DialogResult.OK)
            {
                string u = txt1.Text.Trim(), p = txt2.Text, c = txt3.Text;
                if (string.IsNullOrWhiteSpace(u)) { MessageBox.Show("Please enter a username!\nالرجاء إدخال اسم المستخدم!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (u.Length < 3) { MessageBox.Show("Username must be at least 3 characters!\nاسم المستخدم يجب أن يكون 3 أحرف على الأقل!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (string.IsNullOrWhiteSpace(p)) { MessageBox.Show("Please enter a password!\nالرجاء إدخال كلمة المرور!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (p.Length < 4) { MessageBox.Show("Password must be at least 4 characters!\nكلمة المرور يجب أن تكون 4 أحرف على الأقل!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (p != c) { MessageBox.Show("Passwords do not match!\nكلمات المرور غير متطابقة!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                bool exists = false;
                foreach (User user in users) { if (user.Username.ToLower() == u.ToLower()) { exists = true; break; } }
                if (exists) { MessageBox.Show("Username already exists! Please choose another.\nاسم المستخدم موجود مسبقاً! الرجاء اختيار اسم آخر.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                users.Add(new User(u, p, false));
                MessageBox.Show($"✅ Account created successfully!\n\nUsername: {u}\n\nYou can now login with your credentials.\n\nتم إنشاء الحساب بنجاح!\nيمكنك الآن تسجيل الدخول.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (btnLogin.Text == "Logout")
            {
                var r = MessageBox.Show("Are you sure you want to logout?\nهل تريد تسجيل الخروج؟", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {
                    currentUser = "Guest";
                    isAdmin = false;
                    lblUser.Text = "👤 Guest";
                    btnAdminPanel.Visible = false;
                    btnLogin.Text = "Login";
                    btnRegister.Visible = true;
                    cart.Clear();
                    UpdateCart();
                    UpdateCartButtonsVisibility();
                    MessageBox.Show("Logged out successfully!\nتم تسجيل الخروج بنجاح!", "Logout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            Form f = new Form { Text = "🔐 Login - تسجيل الدخول", Size = new Size(350, 270), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Color.White };
            Label lbl1 = new Label { Text = "Username - اسم المستخدم:", Location = new Point(20, 30), Size = new Size(300, 25), Font = new Font("Arial", 11) };
            f.Controls.Add(lbl1);
            TextBox txt1 = new TextBox { Location = new Point(20, 60), Size = new Size(290, 30), Font = new Font("Arial", 12) };
            f.Controls.Add(txt1);
            Label lbl2 = new Label { Text = "Password - كلمة المرور:", Location = new Point(20, 100), Size = new Size(300, 25), Font = new Font("Arial", 11) };
            f.Controls.Add(lbl2);
            TextBox txt2 = new TextBox { Location = new Point(20, 130), Size = new Size(290, 30), Font = new Font("Arial", 12), PasswordChar = '●' };
            f.Controls.Add(txt2);
            Button btn1 = new Button { Text = "✓ Login", Location = new Point(20, 180), Size = new Size(135, 40), BackColor = Color.FromArgb(76, 175, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 11, FontStyle.Bold), DialogResult = DialogResult.OK };
            f.Controls.Add(btn1);
            Button btn2 = new Button { Text = "✖ Cancel", Location = new Point(175, 180), Size = new Size(135, 40), BackColor = Color.FromArgb(244, 67, 54), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 11, FontStyle.Bold), DialogResult = DialogResult.Cancel };
            f.Controls.Add(btn2);
            f.AcceptButton = btn1;
            f.CancelButton = btn2;

            if (f.ShowDialog() == DialogResult.OK)
            {
                string u = txt1.Text, p = txt2.Text;
                bool success = false;
                foreach (User user in users) { if (user.Username == u && user.Password == p) { currentUser = u; isAdmin = user.IsAdmin; success = true; break; } }
                if (success)
                {
                    lblUser.Text = "👤 " + currentUser + (isAdmin ? " (Admin)" : "");
                    btnAdminPanel.Visible = isAdmin;
                    btnLogin.Text = "Logout";
                    btnRegister.Visible = false;
                    UpdateCartButtonsVisibility();
                    MessageBox.Show($"Welcome {currentUser}! 🎉\nمرحباً {currentUser}!\n\n{(isAdmin ? "Admin access granted" : "")}", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else { MessageBox.Show("Invalid username or password!\nاسم مستخدم أو كلمة مرور خاطئة!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void BtnAdminPanel_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;
            AdminPanel ap = new AdminPanel(products);
            ap.ShowDialog();
            LoadProducts();
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            // التحقق من تسجيل الدخول
            if (currentUser == "Guest")
            {
                MessageBox.Show(
                    "Please login first to add items to cart!\nالرجاء تسجيل الدخول أولاً لإضافة المنتجات!",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (listProducts.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a product first!\nالرجاء اختيار منتج أولاً!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product sp = products[listProducts.SelectedIndex];
            int q = (int)numQuantity.Value;
            if (q > sp.Stock)
            {
                MessageBox.Show($"Not enough stock! Only {sp.Stock} available.\nالمخزون غير كافٍ! فقط {sp.Stock} متاح.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool found = false;
            foreach (CartItem item in cart) { if (item.ProductInfo.Id == sp.Id) { item.Quantity += q; found = true; break; } }
            if (!found) cart.Add(new CartItem(sp, q));
            UpdateCart();
            MessageBox.Show($"✓ Added {q} x {sp.Name} to cart!\nتمت الإضافة للسلة!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            // التحقق من تسجيل الدخول
            if (currentUser == "Guest")
            {
                MessageBox.Show(
                    "Please login first to checkout!\nالرجاء تسجيل الدخول أولاً لإتمام الشراء!",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Your cart is empty!\nسلتك فارغة!", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double t = CalculateTotal();
            string s = $"📋 Order Summary\n\nCustomer: {currentUser}\nItems: {cart.Count}\nTotal: ${t:F2}\n\nConfirm purchase?";
            var r = MessageBox.Show(s, "Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                foreach (CartItem item in cart) item.ProductInfo.Stock -= item.Quantity;
                MessageBox.Show($"✅ Order completed successfully!\nTotal: ${t:F2}\nThank you for shopping!\n\nتم الطلب بنجاح!\nشكراً لتسوقك معنا!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cart.Clear();
                UpdateCart();
                LoadProducts();
            }
        }

        private void BtnClearCart_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;
            var r = MessageBox.Show("Are you sure you want to clear the cart?\nهل تريد تفريغ السلة؟", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes) { cart.Clear(); UpdateCart(); MessageBox.Show("Cart cleared!\nتم تفريغ السلة!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        }

        private void LoadProducts()
        {
            listProducts.Items.Clear();
            foreach (Product p in products) listProducts.Items.Add(p.ToString());
        }

        private void UpdateCart()
        {
            listCart.Items.Clear();
            foreach (CartItem item in cart) listCart.Items.Add(item.ToString());
            lblTotal.Text = $"💰 Total: ${CalculateTotal():F2}";
        }

        private double CalculateTotal()
        {
            double t = 0;
            foreach (CartItem item in cart) t += item.GetTotal();
            return t;
        }
    }
}
