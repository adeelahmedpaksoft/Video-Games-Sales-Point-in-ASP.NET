// =============================================
// UI - Administrator Dashboard
// Includes: Dashboard, Orders, Users, Categories
// =============================================
using VideoGameSalesSystem.BLL;
using VideoGameSalesSystem.DAL;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.UI.Forms
{
    public class AdminDashboard : Form
    {
        private readonly UserDAL _userDAL = new();
        private readonly ProductService _productSvc = new();
        private readonly ReportService _reportSvc = new();
        private readonly OrderService _orderSvc = new();

        private DataGridView dgvUsers = null!, dgvCategories = null!, dgvOrders = null!;
        private Label lblStats = null!;

        // Custom tab panels
        private Panel panelDash = null!, panelOrders = null!, panelUsers = null!, panelCats = null!;
        private Button btnTabDash = null!, btnTabOrders = null!, btnTabUsers = null!, btnTabCats = null!;

        public AdminDashboard()
        {
            InitializeComponent();
            LoadAll();
            ShowTab(0);
        }

        private void InitializeComponent()
        {
            Text = $"Administrator — {Session.CurrentUser!.FullName}";
            Size = new Size(1200, 820);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(13, 13, 23);
            Font = new Font("Segoe UI", 9);

            BuildHeader();
            BuildTabBar();
            BuildDashPanel();
            BuildOrdersPanel();
            BuildUsersPanel();
            BuildCatsPanel();
        }

        // ══════════════════════════════════════════════════
        // HEADER
        // ══════════════════════════════════════════════════
        private void BuildHeader()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(18, 18, 36) };

            header.Controls.Add(new Label { Text = "🔧", Location = new Point(18, 13), AutoSize = true, Font = new Font("Segoe UI", 20) });
            header.Controls.Add(new Label { Text = "Administrator Panel", Location = new Point(65, 10), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(185, 90, 255) });
            header.Controls.Add(new Label { Text = $"Logged in as: {Session.CurrentUser!.FullName}", Location = new Point(66, 40), AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(110, 110, 160) });

            var btnLogout = new Button { Text = "⏻  Logout", Size = new Size(105, 36), BackColor = Color.FromArgb(185, 40, 40), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.Logout(); Close(); };
            header.Controls.Add(btnLogout);
            header.Resize += (s, e) => btnLogout.Location = new Point(header.Width - 125, 17);
            btnLogout.Location = new Point(1065, 17);

            header.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Color.FromArgb(160, 60, 255) });
            Controls.Add(header);
        }

        // ══════════════════════════════════════════════════
        // CUSTOM TAB BAR
        // ══════════════════════════════════════════════════
        private void BuildTabBar()
        {
            var tabBar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(20, 20, 38) };

            btnTabDash = MakeTabBtn("  📊  Dashboard  ", 0, 0);
            btnTabOrders = MakeTabBtn("  📋  Orders  ", 1, 170);
            btnTabUsers = MakeTabBtn("  👥  Users  ", 2, 320);
            btnTabCats = MakeTabBtn("  🏷️  Categories  ", 3, 460);

            tabBar.Controls.AddRange(new Control[] { btnTabDash, btnTabOrders, btnTabUsers, btnTabCats });
            Controls.Add(tabBar);
        }

        private Button MakeTabBtn(string text, int idx, int x)
        {
            var b = new Button { Text = text, Size = new Size(155, 46), Location = new Point(x, 0), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, BackColor = Color.FromArgb(20, 20, 38), ForeColor = Color.FromArgb(110, 110, 160) };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => ShowTab(idx);
            return b;
        }

        private void ShowTab(int idx)
        {
            panelDash.Visible = idx == 0;
            panelOrders.Visible = idx == 1;
            panelUsers.Visible = idx == 2;
            panelCats.Visible = idx == 3;

            foreach (var (btn, i) in new[] { (btnTabDash, 0), (btnTabOrders, 1), (btnTabUsers, 2), (btnTabCats, 3) })
            {
                btn.BackColor = i == idx ? Color.FromArgb(13, 13, 23) : Color.FromArgb(20, 20, 38);
                btn.ForeColor = i == idx ? Color.White : Color.FromArgb(110, 110, 160);
            }

            if (idx == 1) LoadOrders();
        }

        // ══════════════════════════════════════════════════
        // DASHBOARD PANEL
        // ══════════════════════════════════════════════════
        private void BuildDashPanel()
        {
            panelDash = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 13, 23), Visible = false };

            var container = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 13, 23), Padding = new Padding(30) };

            var title = new Label { Text = "System Overview", Dock = DockStyle.Top, Height = 50, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(185, 90, 255), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) };
            container.Controls.Add(title);

            var cardFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(10) };

            // Stat cards will be filled in LoadAll()
            lblStats = new Label
            {
                AutoSize = false,
                Size = new Size(900, 400),
                Font = new Font("Segoe UI", 13),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(20)
            };
            cardFlow.Controls.Add(lblStats);
            container.Controls.Add(cardFlow);

            panelDash.Controls.Add(container);
            Controls.Add(panelDash);
        }

        // ══════════════════════════════════════════════════
        // ORDERS PANEL  ← NEW
        // ══════════════════════════════════════════════════
        private void BuildOrdersPanel()
        {
            panelOrders = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 13, 23), Visible = false };

            // Top label
            var topBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(20, 20, 38) };
            topBar.Controls.Add(new Label { Text = "📋  All Customer Orders — Approve / Manage", Location = new Point(16, 10), AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(255, 195, 55) });

            // Orders grid
            dgvOrders = MakeGrid(Color.FromArgb(255, 195, 55));
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.AddRange(
                GCol("OrderID", "Order #", 75),
                GCol("CustomerName", "Customer", 170),
                GCol("CustomerEmail", "Email", 180),
                GCol("OrderDate", "Date", 140),
                GCol("ItemCount", "Items", 60),
                GCol("TotalAmount", "Total", 100),
                GCol("Status", "Status", 115));

            dgvOrders.CellFormatting += (s, e) =>
            {
                var prop = dgvOrders.Columns[e.ColumnIndex].DataPropertyName;
                if (prop == "TotalAmount" && e.Value != null)
                    e.Value = Convert.ToDecimal(e.Value).ToString("C");
                if (prop == "Status" && e.Value != null)
                    e.CellStyle!.ForeColor = e.Value.ToString() switch
                    {
                        "Completed" => Color.FromArgb(60, 210, 110),
                        "Pending" => Color.FromArgb(255, 195, 55),
                        "Processing" => Color.FromArgb(90, 170, 255),
                        "Cancelled" => Color.FromArgb(255, 90, 90),
                        _ => Color.White
                    };
            };
            dgvOrders.Dock = DockStyle.Fill;

            // Action bar — status buttons + view items
            var actionBar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.FromArgb(18, 18, 34) };

            var lblAction = new Label { Text = "Set status:", Location = new Point(14, 18), AutoSize = true, ForeColor = Color.FromArgb(130, 130, 175), Font = new Font("Segoe UI", 9) };
            actionBar.Controls.Add(lblAction);

            int bx = 100;
            void AddStatusBtn(string status, Color color)
            {
                var btn = MakeBtn(status, color, Color.FromArgb(13, 13, 23), 120, 34);
                btn.Location = new Point(bx, 11);
                btn.Click += (s, e) =>
                {
                    if (dgvOrders.CurrentRow?.DataBoundItem is not Order o)
                    { MessageBox.Show("Select an order first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                    if (o.Status == status)
                    { MessageBox.Show($"Order is already '{status}'.", "No Change"); return; }

                    _orderSvc.UpdateStatus(o.OrderID, status);
                    LoadOrders();
                    MessageBox.Show($"✅ Order #{o.OrderID} set to '{status}'.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };
                actionBar.Controls.Add(btn);
                bx += 128;
            }

            AddStatusBtn("Pending", Color.FromArgb(200, 150, 30));
            AddStatusBtn("Processing", Color.FromArgb(40, 110, 200));
            AddStatusBtn("Completed", Color.FromArgb(35, 155, 75));
            AddStatusBtn("Cancelled", Color.FromArgb(175, 40, 40));

            // View items button
            var btnView = MakeBtn("📄 View Items", Color.FromArgb(110, 70, 200), Color.White, 135, 34);
            btnView.Location = new Point(bx + 10, 11);
            btnView.Click += (s, e) =>
            {
                if (dgvOrders.CurrentRow?.DataBoundItem is not Order o) return;
                var items = _orderSvc.GetOrderItems(o.OrderID);
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"Order #{o.OrderID}  —  {o.CustomerName}  ({o.CustomerEmail})");
                sb.AppendLine($"Date: {o.OrderDate:dd MMM yyyy  HH:mm}    Status: {o.Status}");
                sb.AppendLine(new string('─', 55));
                foreach (var it in items)
                    sb.AppendLine($"  {it.ProductTitle,-30}  x{it.Quantity}   {it.UnitPrice:C}  =  {it.Subtotal:C}");
                sb.AppendLine(new string('─', 55));
                sb.AppendLine($"  ORDER TOTAL:   {o.TotalAmount:C}");
                MessageBox.Show(sb.ToString(), "Order Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            actionBar.Controls.Add(btnView);

            // Refresh button
            var btnRefresh = MakeBtn("🔄 Refresh", Color.FromArgb(40, 40, 65), Color.FromArgb(180, 180, 220), 110, 34);
            btnRefresh.Location = new Point(bx + 155, 11);
            btnRefresh.Click += (s, e) => LoadOrders();
            actionBar.Controls.Add(btnRefresh);

            panelOrders.Controls.Add(dgvOrders);
            panelOrders.Controls.Add(actionBar);
            panelOrders.Controls.Add(topBar);
            Controls.Add(panelOrders);
        }

        // ══════════════════════════════════════════════════
        // USERS PANEL
        // ══════════════════════════════════════════════════
        private void BuildUsersPanel()
        {
            panelUsers = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 13, 23), Visible = false };

            var topBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(20, 20, 38) };
            topBar.Controls.Add(new Label { Text = "👥  User Account Management", Location = new Point(16, 10), AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(185, 90, 255) });

            dgvUsers = MakeGrid(Color.FromArgb(185, 90, 255));
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.AddRange(
                GCol("UserID", "ID", 50),
                GCol("Username", "Username", 130),
                GCol("FullName", "Full Name", 170),
                GCol("Email", "Email", 200),
                GCol("RoleName", "Role", 115),
                GCol("IsActive", "Active", 70),
                GCol("CreatedAt", "Registered", 130));

            dgvUsers.CellFormatting += (s, e) =>
            {
                var prop = dgvUsers.Columns[e.ColumnIndex].DataPropertyName;
                if (prop == "RoleName" && e.Value != null)
                    e.CellStyle!.ForeColor = e.Value.ToString() switch
                    {
                        "Administrator" => Color.FromArgb(185, 90, 255),
                        "StoreManager" => Color.FromArgb(255, 180, 55),
                        _ => Color.FromArgb(90, 180, 255)
                    };
                if (prop == "IsActive" && e.Value is bool active)
                {
                    e.Value = active ? "✅ Yes" : "❌ No";
                    e.CellStyle!.ForeColor = active ? Color.FromArgb(60, 210, 110) : Color.FromArgb(255, 90, 90);
                }
            };
            dgvUsers.Dock = DockStyle.Fill;

            var actionBar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.FromArgb(18, 18, 34) };

            var roles = _userDAL.GetAllRoles();
            var cboRole = new ComboBox { Location = new Point(14, 13), Width = 155, DataSource = roles, DisplayMember = "RoleName", ValueMember = "RoleID", DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(30, 30, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
            actionBar.Controls.Add(cboRole);

            var btnSetRole = MakeBtn("Set Role", Color.FromArgb(185, 90, 255), Color.White, 105, 34);
            btnSetRole.Location = new Point(178, 11);
            btnSetRole.Click += (s, e) =>
            {
                if (dgvUsers.CurrentRow?.DataBoundItem is User u && cboRole.SelectedValue is int rid)
                {
                    if (u.UserID == Session.CurrentUser!.UserID) { MessageBox.Show("Cannot change your own role!"); return; }
                    _userDAL.UpdateUserRole(u.UserID, rid);
                    LoadAll();
                    MessageBox.Show($"Role updated for {u.Username}.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            actionBar.Controls.Add(btnSetRole);

            var btnToggle = MakeBtn("Enable / Disable", Color.FromArgb(200, 140, 30), Color.FromArgb(13, 13, 23), 145, 34);
            btnToggle.Location = new Point(292, 11);
            btnToggle.Click += (s, e) =>
            {
                if (dgvUsers.CurrentRow?.DataBoundItem is User u)
                {
                    if (u.UserID == Session.CurrentUser!.UserID) { MessageBox.Show("Cannot disable yourself!"); return; }
                    _userDAL.ToggleUserActive(u.UserID, !u.IsActive);
                    LoadAll();
                }
            };
            actionBar.Controls.Add(btnToggle);

            panelUsers.Controls.Add(dgvUsers);
            panelUsers.Controls.Add(actionBar);
            panelUsers.Controls.Add(topBar);
            Controls.Add(panelUsers);
        }

        // ══════════════════════════════════════════════════
        // CATEGORIES PANEL
        // ══════════════════════════════════════════════════
        private void BuildCatsPanel()
        {
            panelCats = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 13, 23), Visible = false };

            var topBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(20, 20, 38) };
            topBar.Controls.Add(new Label { Text = "🏷️  Product Categories", Location = new Point(16, 10), AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(60, 200, 220) });

            dgvCategories = MakeGrid(Color.FromArgb(60, 200, 220));
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.Columns.AddRange(
                GCol("CategoryID", "ID", 55),
                GCol("CategoryName", "Category", 220),
                GCol("Description", "Description", 400));
            dgvCategories.Dock = DockStyle.Fill;

            var addBar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.FromArgb(18, 18, 34) };
            addBar.Controls.Add(new Label { Text = "New category:", Location = new Point(14, 18), AutoSize = true, ForeColor = Color.FromArgb(130, 130, 175), Font = new Font("Segoe UI", 9) });

            var txtName = new TextBox { PlaceholderText = "Category name...", Location = new Point(118, 14), Size = new Size(185, 28), BackColor = Color.FromArgb(28, 28, 50), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9) };
            var txtDesc = new TextBox { PlaceholderText = "Description...", Location = new Point(312, 14), Size = new Size(280, 28), BackColor = Color.FromArgb(28, 28, 50), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9) };
            addBar.Controls.AddRange(new Control[] { txtName, txtDesc });

            var btnAdd = MakeBtn("➕ Add", Color.FromArgb(40, 185, 100), Color.White, 90, 34);
            btnAdd.Location = new Point(602, 11);
            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Category name is required!"); return; }
                _productSvc.AddCategory(txtName.Text.Trim(), txtDesc.Text.Trim());
                txtName.Clear(); txtDesc.Clear();
                LoadAll();
                MessageBox.Show("Category added.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            addBar.Controls.Add(btnAdd);

            panelCats.Controls.Add(dgvCategories);
            panelCats.Controls.Add(addBar);
            panelCats.Controls.Add(topBar);
            Controls.Add(panelCats);
        }

        // ══════════════════════════════════════════════════
        // DATA
        // ══════════════════════════════════════════════════
        private void LoadAll()
        {
            dgvUsers.DataSource = _userDAL.GetAllUsers();
            dgvCategories.DataSource = _productSvc.GetCategories();

            var (revenue, orders, products) = _reportSvc.GetDashboardStats();
            int users = _userDAL.GetAllUsers().Count;
            int pending = _orderSvc.GetAllOrders().Count(o => o.Status == "Pending");

            lblStats.Text =
                $"📦   Total Products in Store:      {products}\n\n" +
                $"🛒   Total Orders (all time):       {orders}\n\n" +
                $"⏳   Pending Orders (need action):  {pending}\n\n" +
                $"💰   Total Revenue (completed):     {revenue:C}\n\n" +
                $"👥   Registered Users:              {users}\n\n\n" +
                $"👉   Go to the  📋 Orders  tab to approve or manage customer orders.";
        }

        private void LoadOrders() =>
            dgvOrders.DataSource = _orderSvc.GetAllOrders();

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
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(22, 22, 42), ForeColor = accent, Font = new Font("Segoe UI", 9, FontStyle.Bold), Padding = new Padding(8, 0, 0, 0) },
            DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(16, 16, 28), ForeColor = Color.FromArgb(215, 215, 235), SelectionBackColor = Color.FromArgb(60, 30, 100), SelectionForeColor = Color.White, Padding = new Padding(6, 0, 0, 0) },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(21, 21, 38), ForeColor = Color.FromArgb(215, 215, 235), SelectionBackColor = Color.FromArgb(60, 30, 100), SelectionForeColor = Color.White }
        };

        private static DataGridViewTextBoxColumn GCol(string prop, string header, int width) =>
            new() { DataPropertyName = prop, HeaderText = header, Width = width, MinimumWidth = 40 };

        private static Button MakeBtn(string text, Color bg, Color fg, int w, int h)
        {
            var b = new Button { Text = text, BackColor = bg, ForeColor = fg, Width = w, Height = h, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bg, 0.2f);
            return b;
        }
    }
}