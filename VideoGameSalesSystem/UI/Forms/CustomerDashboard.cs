// =============================================
// UI - Customer Dashboard
// Fixed: search bar visible, checkout button always visible
// Uses absolute positioning to avoid docking conflicts
// =============================================
using VideoGameSalesSystem.BLL;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.UI.Forms
{
    public class CustomerDashboard : Form
    {
        private readonly ProductService _productSvc = new();
        private readonly OrderService _orderSvc = new();

        // Browse tab controls
        private TextBox txtSearch = null!;
        private ComboBox cboCategory = null!;
        private DataGridView dgvProducts = null!;

        // Cart tab controls
        private DataGridView dgvCart = null!;
        private Label lblCartTotal = null!;
        private Label lblCartBadge = null!;

        // Orders tab controls
        private DataGridView dgvOrders = null!;

        // Typed cart row — prevents InvalidCastException
        private class CartRow
        {
            public string Title { get; set; } = "";
            public int Quantity { get; set; }
            public string Price { get; set; } = "";
            public string Subtotal { get; set; } = "";
        }
        private readonly List<CartRow> _cartRows = new();

        // Tab panels (we manage visibility ourselves)
        private Panel panelBrowse = null!, panelCart = null!, panelOrders = null!;
        private Button tabBrowseBtn = null!, tabCartBtn = null!, tabOrdersBtn = null!;
        private int activeTab = 0;

        public CustomerDashboard()
        {
            InitializeComponent();
            LoadCategories();
            LoadProducts();
            LoadMyOrders();
            ShowTab(0);
        }

        private void InitializeComponent()
        {
            Text = "Video Game Store — Customer Portal";
            Size = new Size(1200, 820);
            MinimumSize = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(13, 13, 23);
            Font = new Font("Segoe UI", 9);

            BuildHeader();    // top 70px
            BuildTabBar();    // next 46px
            BuildBrowsePanel();
            BuildCartPanel();
            BuildOrdersPanel();
        }

        // ══════════════════════════════════════════════════
        // HEADER  (height=70, docked top)
        // ══════════════════════════════════════════════════
        private void BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(18, 18, 36)
            };

            header.Controls.Add(new Label
            {
                Text = "🎮",
                Location = new Point(18, 13),
                AutoSize = true,
                Font = new Font("Segoe UI", 20)
            });
            header.Controls.Add(new Label
            {
                Text = "Video Game Store",
                Location = new Point(65, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 180, 255)
            });
            header.Controls.Add(new Label
            {
                Text = $"Welcome, {Session.CurrentUser!.FullName}",
                Location = new Point(66, 40),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(110, 110, 160)
            });

            // Cart badge — anchored right
            lblCartBadge = new Label
            {
                Text = "🛒  Cart: 0 items",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 210, 110),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            header.Controls.Add(lblCartBadge);
            header.Resize += (s, e) =>
                lblCartBadge.Location = new Point(header.Width - 270, 25);
            lblCartBadge.Location = new Point(900, 25);

            // Logout button — anchored right
            var btnLogout = new Button
            {
                Text = "⏻  Logout",
                Size = new Size(105, 36),
                BackColor = Color.FromArgb(185, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.Logout(); Close(); };
            header.Controls.Add(btnLogout);
            header.Resize += (s, e) =>
                btnLogout.Location = new Point(header.Width - 125, 17);
            btnLogout.Location = new Point(1065, 17);

            // Bottom accent line
            header.Controls.Add(new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 3,
                BackColor = Color.FromArgb(45, 110, 230)
            });

            Controls.Add(header);
        }

        // ══════════════════════════════════════════════════
        // CUSTOM TAB BAR  (height=46, docked top)
        // ══════════════════════════════════════════════════
        private void BuildTabBar()
        {
            var tabBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.FromArgb(20, 20, 38)
            };

            tabBrowseBtn = MakeTabBtn("  🛍  Browse Games  ", 0);
            tabCartBtn = MakeTabBtn("  🛒  My Cart  ", 1);
            tabOrdersBtn = MakeTabBtn("  📋  My Orders  ", 2);

            tabBrowseBtn.Location = new Point(0, 0);
            tabCartBtn.Location = new Point(180, 0);
            tabOrdersBtn.Location = new Point(340, 0);

            tabBar.Controls.AddRange(new Control[] { tabBrowseBtn, tabCartBtn, tabOrdersBtn });
            Controls.Add(tabBar);
        }

        private Button MakeTabBtn(string text, int idx)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(175, 46),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.FromArgb(110, 110, 160)
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => ShowTab(idx);
            return b;
        }

        private void ShowTab(int idx)
        {
            activeTab = idx;
            panelBrowse.Visible = idx == 0;
            panelCart.Visible = idx == 1;
            panelOrders.Visible = idx == 2;

            var active = Color.FromArgb(13, 13, 23);
            var inactive = Color.FromArgb(20, 20, 38);
            var activeFg = Color.White;
            var inactiveFg = Color.FromArgb(110, 110, 160);

            tabBrowseBtn.BackColor = idx == 0 ? active : inactive;
            tabBrowseBtn.ForeColor = idx == 0 ? activeFg : inactiveFg;
            tabCartBtn.BackColor = idx == 1 ? active : inactive;
            tabCartBtn.ForeColor = idx == 1 ? activeFg : inactiveFg;
            tabOrdersBtn.BackColor = idx == 2 ? active : inactive;
            tabOrdersBtn.ForeColor = idx == 2 ? activeFg : inactiveFg;
        }

        // ══════════════════════════════════════════════════
        // BROWSE PANEL  (fill remaining space)
        // ══════════════════════════════════════════════════
        private void BuildBrowsePanel()
        {
            panelBrowse = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 13, 23),
                Visible = false
            };

            // ── Search bar (docked top INSIDE the panel) ──
            var searchBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(20, 20, 38),
                Padding = new Padding(14, 0, 14, 0)
            };

            searchBar.Controls.Add(new Label
            {
                Text = "Search:",
                Location = new Point(14, 18),
                AutoSize = true,
                ForeColor = Color.FromArgb(130, 130, 175),
                Font = new Font("Segoe UI", 9)
            });

            txtSearch = new TextBox
            {
                Location = new Point(74, 14),
                Size = new Size(260, 28),
                BackColor = Color.FromArgb(28, 28, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Search title, publisher..."
            };
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadProducts(); };
            searchBar.Controls.Add(txtSearch);

            searchBar.Controls.Add(new Label
            {
                Text = "Category:",
                Location = new Point(348, 18),
                AutoSize = true,
                ForeColor = Color.FromArgb(130, 130, 175),
                Font = new Font("Segoe UI", 9)
            });

            cboCategory = new ComboBox
            {
                Location = new Point(420, 14),
                Size = new Size(165, 28),
                BackColor = Color.FromArgb(28, 28, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            searchBar.Controls.Add(cboCategory);

            var btnGo = MakeBtn("🔍  Search", Color.FromArgb(45, 110, 210), Color.White, 105, 30);
            btnGo.Location = new Point(598, 13);
            btnGo.Click += (s, e) => LoadProducts();
            searchBar.Controls.Add(btnGo);

            var btnReset = MakeBtn("✕  Clear", Color.FromArgb(40, 40, 65), Color.FromArgb(180, 180, 220), 82, 30);
            btnReset.Location = new Point(712, 13);
            btnReset.Click += (s, e) => { txtSearch.Clear(); cboCategory.SelectedIndex = 0; LoadProducts(); };
            searchBar.Controls.Add(btnReset);

            // ── Bottom action bar (docked bottom INSIDE panel) ──
            var bottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = Color.FromArgb(18, 18, 34)
            };

            var btnAddCart = MakeBtn("➕   Add to Cart", Color.FromArgb(35, 160, 80), Color.White, 170, 38);
            btnAddCart.Location = new Point(14, 8);
            btnAddCart.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAddCart.Click += BtnAddToCart_Click;
            bottomBar.Controls.Add(btnAddCart);

            bottomBar.Controls.Add(new Label
            {
                Text = "💡  Select a game row, then click Add to Cart",
                Location = new Point(200, 18),
                AutoSize = true,
                ForeColor = Color.FromArgb(70, 70, 110),
                Font = new Font("Segoe UI", 8, FontStyle.Italic)
            });

            // ── Products grid ──
            dgvProducts = MakeGrid(Color.FromArgb(80, 160, 255));
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.AddRange(
                Col("Title", "Game Title", 250),
                Col("CategoryName", "Category", 110),
                Col("Platform", "Platform", 110),
                Col("Publisher", "Publisher", 130),
                Col("ReleaseYear", "Year", 55),
                Col("Price", "Price", 85),
                Col("StockQuantity", "Stock", 65));

            dgvProducts.CellFormatting += (s, e) =>
            {
                var prop = dgvProducts.Columns[e.ColumnIndex].DataPropertyName;
                if (prop == "Price" && e.Value != null)
                    e.Value = Convert.ToDecimal(e.Value).ToString("C");
                if (prop == "StockQuantity" && e.Value != null)
                {
                    int q = Convert.ToInt32(e.Value);
                    e.CellStyle!.ForeColor = q <= 5 ? Color.FromArgb(255, 90, 90) :
                                             q <= 10 ? Color.FromArgb(255, 175, 45) :
                                                       Color.FromArgb(80, 210, 120);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            };
            dgvProducts.Dock = DockStyle.Fill;

            // Add in correct order: bottom bar first, then grid, then search bar last
            panelBrowse.Controls.Add(dgvProducts);
            panelBrowse.Controls.Add(bottomBar);
            panelBrowse.Controls.Add(searchBar);

            Controls.Add(panelBrowse);
        }

        // ══════════════════════════════════════════════════
        // CART PANEL
        // ══════════════════════════════════════════════════
        private void BuildCartPanel()
        {
            panelCart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 13, 23),
                Visible = false
            };

            // ── Top label ──
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(20, 20, 38)
            };
            topBar.Controls.Add(new Label
            {
                Text = "🛒  Shopping Cart",
                Location = new Point(16, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 210, 110)
            });

            // ── Total bar ──
            var totalBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.FromArgb(20, 20, 38)
            };
            totalBar.Controls.Add(new Label
            {
                Text = "ORDER TOTAL:",
                Location = new Point(16, 14),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 120, 165)
            });
            lblCartTotal = new Label
            {
                Text = "$0.00",
                Location = new Point(150, 9),
                Size = new Size(220, 36),
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 210, 110)
            };
            totalBar.Controls.Add(lblCartTotal);

            // ── Action bar ──
            var actionBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = Color.FromArgb(16, 16, 28)
            };

            var btnRemove = MakeBtn("🗑  Remove Item", Color.FromArgb(160, 40, 40), Color.White, 140, 36);
            btnRemove.Location = new Point(14, 9);
            btnRemove.Click += (s, e) =>
            {
                int i = dgvCart.CurrentRow?.Index ?? -1;
                if (i >= 0 && i < Session.Cart.Count) { Session.Cart.RemoveAt(i); RefreshCart(); }
            };
            actionBar.Controls.Add(btnRemove);

            var btnClear = MakeBtn("🗑  Clear All", Color.FromArgb(38, 38, 62), Color.FromArgb(190, 190, 220), 115, 36);
            btnClear.Location = new Point(164, 9);
            btnClear.Click += (s, e) => { Session.Cart.Clear(); RefreshCart(); };
            actionBar.Controls.Add(btnClear);

            // Checkout button — large, right side, always visible
            var btnCheckout = MakeBtn("✅   Place Order  →", Color.FromArgb(28, 148, 72), Color.White, 195, 38);
            btnCheckout.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCheckout.Location = new Point(970, 8);
            btnCheckout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCheckout.Click += BtnPlaceOrder_Click;
            actionBar.Controls.Add(btnCheckout);
            // reposition on resize
            actionBar.Resize += (s, e) =>
                btnCheckout.Location = new Point(actionBar.Width - 210, 8);

            // ── Cart grid ──
            dgvCart = MakeGrid(Color.FromArgb(60, 210, 110));
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.AddRange(
                Col("Title", "Game Title", 370),
                Col("Quantity", "Qty", 60),
                Col("Price", "Unit Price", 120),
                Col("Subtotal", "Subtotal", 120));
            dgvCart.Dock = DockStyle.Fill;

            panelCart.Controls.Add(dgvCart);
            panelCart.Controls.Add(totalBar);
            panelCart.Controls.Add(actionBar);
            panelCart.Controls.Add(topBar);

            Controls.Add(panelCart);
        }

        // ══════════════════════════════════════════════════
        // ORDERS PANEL
        // ══════════════════════════════════════════════════
        private void BuildOrdersPanel()
        {
            panelOrders = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 13, 23),
                Visible = false
            };

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(20, 20, 38)
            };
            topBar.Controls.Add(new Label
            {
                Text = "📋  My Order History",
                Location = new Point(16, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 175, 55)
            });

            var actionBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = Color.FromArgb(18, 18, 34)
            };

            var btnRefresh = MakeBtn("🔄  Refresh", Color.FromArgb(45, 110, 210), Color.White, 125, 36);
            btnRefresh.Location = new Point(14, 9);
            btnRefresh.Click += (s, e) => LoadMyOrders();
            actionBar.Controls.Add(btnRefresh);

            var btnDetail = MakeBtn("📄  View Details", Color.FromArgb(110, 72, 195), Color.White, 145, 36);
            btnDetail.Location = new Point(148, 9);
            btnDetail.Click += (s, e) =>
            {
                if (dgvOrders.CurrentRow?.DataBoundItem is not Order o) return;
                var its = _orderSvc.GetOrderItems(o.OrderID);
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"Order #{o.OrderID}  —  {o.OrderDate:dd MMM yyyy  HH:mm}");
                sb.AppendLine($"Status: {o.Status}");
                sb.AppendLine(new string('─', 52));
                foreach (var it in its)
                    sb.AppendLine($"  {it.ProductTitle,-30}  x{it.Quantity}   {it.UnitPrice:C}  =  {it.Subtotal:C}");
                sb.AppendLine(new string('─', 52));
                sb.AppendLine($"  TOTAL:   {o.TotalAmount:C}");
                MessageBox.Show(sb.ToString(), "Order Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            actionBar.Controls.Add(btnDetail);

            dgvOrders = MakeGrid(Color.FromArgb(220, 175, 55));
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.AddRange(
                Col("OrderID", "Order #", 85),
                Col("OrderDate", "Date", 150),
                Col("ItemCount", "Items", 65),
                Col("TotalAmount", "Total", 110),
                Col("Status", "Status", 120));
            dgvOrders.CellFormatting += (s, e) =>
            {
                var prop = dgvOrders.Columns[e.ColumnIndex].DataPropertyName;
                if (prop == "TotalAmount" && e.Value != null)
                    e.Value = Convert.ToDecimal(e.Value).ToString("C");
                if (prop == "Status" && e.Value != null)
                    e.CellStyle!.ForeColor = e.Value.ToString() switch
                    {
                        "Completed" => Color.FromArgb(60, 210, 110),
                        "Pending" => Color.FromArgb(255, 195, 50),
                        "Processing" => Color.FromArgb(90, 170, 255),
                        "Cancelled" => Color.FromArgb(255, 90, 90),
                        _ => Color.White
                    };
            };
            dgvOrders.Dock = DockStyle.Fill;

            panelOrders.Controls.Add(dgvOrders);
            panelOrders.Controls.Add(actionBar);
            panelOrders.Controls.Add(topBar);

            Controls.Add(panelOrders);
        }

        // ══════════════════════════════════════════════════
        // DATA LOADERS
        // ══════════════════════════════════════════════════
        private void LoadProducts()
        {
            var kw = txtSearch?.Text.Trim() ?? "";
            var catID = cboCategory?.SelectedValue is int v ? v : 0;
            dgvProducts.DataSource = string.IsNullOrEmpty(kw) && catID == 0
                ? _productSvc.GetAvailableProducts()
                : _productSvc.SearchProducts(kw, catID);
        }

        private void LoadCategories()
        {
            var cats = _productSvc.GetCategories();
            cats.Insert(0, new Category { CategoryID = 0, CategoryName = "All Categories" });
            cboCategory.DataSource = cats;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
        }

        private void LoadMyOrders() =>
            dgvOrders.DataSource = _orderSvc.GetMyOrders(Session.CurrentUser!.UserID);

        private void RefreshCart()
        {
            _cartRows.Clear();
            foreach (var c in Session.Cart)
                _cartRows.Add(new CartRow
                {
                    Title = c.Product.Title,
                    Quantity = c.Quantity,
                    Price = c.Product.Price.ToString("C"),
                    Subtotal = c.Subtotal.ToString("C")
                });
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cartRows;

            decimal total = Session.Cart.Sum(c => c.Subtotal);
            lblCartTotal.Text = total.ToString("C");
            lblCartBadge.Text = $"🛒  Cart: {Session.Cart.Count} item{(Session.Cart.Count != 1 ? "s" : "")}";
        }

        // ══════════════════════════════════════════════════
        // ACTIONS
        // ══════════════════════════════════════════════════
        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not Product p)
            { MessageBox.Show("Please select a game row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var ex = Session.Cart.FirstOrDefault(c => c.Product.ProductID == p.ProductID);
            if (ex != null) ex.Quantity++;
            else Session.Cart.Add(new CartItem { Product = p, Quantity = 1 });

            RefreshCart();
            ShowTab(1);
        }

        private void BtnPlaceOrder_Click(object? sender, EventArgs e)
        {
            if (Session.Cart.Count == 0)
            { MessageBox.Show("Your cart is empty!", "Cart Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            decimal total = Session.Cart.Sum(c => c.Subtotal);
            if (MessageBox.Show($"Confirm purchase of {Session.Cart.Count} game(s) for {total:C}?",
                "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var (ok, id) = _orderSvc.PlaceOrder(Session.CurrentUser!.UserID, Session.Cart);
            if (ok)
            {
                Session.Cart.Clear(); RefreshCart(); LoadMyOrders(); LoadProducts();
                ShowTab(2);
                MessageBox.Show($"✅  Order #{id} placed successfully!\nThank you for your purchase.",
                    "Order Placed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("❌  Order failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ══════════════════════════════════════════════════
        // HELPERS
        // ══════════════════════════════════════════════════
        private static DataGridView MakeGrid(Color accent) => new DataGridView
        {
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            BackgroundColor = Color.FromArgb(16, 16, 28),
            GridColor = Color.FromArgb(32, 32, 54),
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            RowTemplate = { Height = 32 },
            Font = new Font("Segoe UI", 9),
            ColumnHeadersHeight = 36,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(22, 22, 42),
                ForeColor = accent,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0)
            },
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(16, 16, 28),
                ForeColor = Color.FromArgb(215, 215, 235),
                SelectionBackColor = Color.FromArgb(35, 80, 160),
                SelectionForeColor = Color.White,
                Padding = new Padding(6, 0, 0, 0)
            },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(21, 21, 38),
                ForeColor = Color.FromArgb(215, 215, 235),
                SelectionBackColor = Color.FromArgb(35, 80, 160),
                SelectionForeColor = Color.White
            }
        };

        private static DataGridViewTextBoxColumn Col(string prop, string header, int width) =>
            new() { DataPropertyName = prop, HeaderText = header, Width = width, MinimumWidth = 40 };

        private static Button MakeBtn(string text, Color bg, Color fg, int w, int h)
        {
            var b = new Button
            {
                Text = text,
                BackColor = bg,
                ForeColor = fg,
                Width = w,
                Height = h,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bg, 0.2f);
            return b;
        }
    }
}