// =============================================
// UI - Store Manager Dashboard
// =============================================
using VideoGameSalesSystem.BLL;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.UI.Forms
{
    public class ManagerDashboard : Form
    {
        private readonly ProductService _productSvc = new();
        private readonly OrderService _orderSvc = new();
        private readonly ReportService _reportSvc = new();

        private TabControl tabs = null!;
        private DataGridView dgvProducts = null!, dgvOrders = null!, dgvReport = null!, dgvLowStock = null!;

        // Product form controls
        private TextBox txtTitle = null!, txtPrice = null!, txtStock = null!, txtPlatform = null!, txtPublisher = null!, txtYear = null!, txtDesc = null!;
        private ComboBox cboCat = null!;
        private CheckBox chkAvail = null!;
        private int selectedProductID = 0;

        public ManagerDashboard()
        {
            InitializeComponent();
            LoadAll();
        }

        private void InitializeComponent()
        {
            Text = $"Store Manager - {Session.CurrentUser!.FullName}";
            Size = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 18, 30);
            Font = new Font("Segoe UI", 9);

            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(30, 30, 50) };
            var lbl = new Label
            {
                Text = $"🏪  Store Manager Dashboard  |  {Session.CurrentUser!.FullName}",
                Dock = DockStyle.Left, Width = 700,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 180, 60),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };
            var btnLogout = new Button
            {
                Text = "Logout", Dock = DockStyle.Right, Width = 100,
                BackColor = Color.FromArgb(200, 80, 80), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.Logout(); Close(); };
            header.Controls.AddRange(new Control[] { lbl, btnLogout });
            Controls.Add(header);

            tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            tabs.TabPages.Add(BuildProductsTab());
            tabs.TabPages.Add(BuildOrdersTab());
            tabs.TabPages.Add(BuildReportTab());
            tabs.TabPages.Add(BuildLowStockTab());
            Controls.Add(tabs);
        }

        // ─── PRODUCTS TAB ─────────────────────────────────────────
        private TabPage BuildProductsTab()
        {
            var tab = new TabPage("  📦  Products  ") { BackColor = Color.FromArgb(22, 22, 38) };

            // Split: left = grid, right = form
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 700,
                BackColor = Color.FromArgb(22, 22, 38)
            };

            // LEFT: Product grid
            dgvProducts = CreateGrid();
            dgvProducts.Columns.AddRange(
                Col("ProductID", "ID", 45, false),
                Col("Title", "Title", 200),
                Col("CategoryName", "Category", 100),
                Col("Price", "Price", 75),
                Col("StockQuantity", "Stock", 60),
                Col("Platform", "Platform", 100),
                Col("IsAvailable", "Active", 55));
            dgvProducts.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == dgvProducts.Columns["Price"]?.Index && e.Value != null)
                    e.Value = ((decimal)e.Value).ToString("C");
                if (e.ColumnIndex == dgvProducts.Columns["StockQuantity"]?.Index && e.Value is int qty && qty <= 10)
                    e.CellStyle!.ForeColor = Color.FromArgb(255, 150, 50);
            };
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            split.Panel1.Controls.Add(dgvProducts);
            dgvProducts.Dock = DockStyle.Fill;

            // RIGHT: Form
            var formPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(28, 28, 48), Padding = new Padding(15) };
            int y = 10;

            void AddFormField(string label, Control ctrl, ref int yPos)
            {
                formPanel.Controls.Add(new Label { Text = label, Location = new Point(10, yPos), AutoSize = true, ForeColor = Color.FromArgb(180, 180, 200), Font = new Font("Segoe UI", 8, FontStyle.Bold) });
                ctrl.Location = new Point(10, yPos + 20);
                ctrl.Width = 220;
                formPanel.Controls.Add(ctrl);
                yPos += 58;
            }

            txtTitle = new TextBox(); StyleInput(txtTitle); AddFormField("Title *", txtTitle, ref y);

            cboCat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(40, 40, 65), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            AddFormField("Category *", cboCat, ref y);

            txtPrice = new TextBox(); StyleInput(txtPrice); AddFormField("Price *", txtPrice, ref y);
            txtStock = new TextBox(); StyleInput(txtStock); AddFormField("Stock Quantity *", txtStock, ref y);
            txtPlatform = new TextBox(); StyleInput(txtPlatform); AddFormField("Platform", txtPlatform, ref y);
            txtPublisher = new TextBox(); StyleInput(txtPublisher); AddFormField("Publisher", txtPublisher, ref y);
            txtYear = new TextBox(); StyleInput(txtYear); AddFormField("Release Year", txtYear, ref y);
            txtDesc = new TextBox { Multiline = true, Height = 60 }; StyleInput(txtDesc); AddFormField("Description", txtDesc, ref y);

            chkAvail = new CheckBox { Text = "Available for sale", Location = new Point(10, y), ForeColor = Color.White, Checked = true };
            formPanel.Controls.Add(chkAvail); y += 30;

            var btnAdd = StyleButton("➕ Add New", Color.FromArgb(80, 200, 120), Color.FromArgb(18, 18, 30));
            btnAdd.Location = new Point(10, y); btnAdd.Width = 105;
            btnAdd.Click += BtnAddProduct_Click;

            var btnUpdate = StyleButton("✏️ Update", Color.FromArgb(100, 200, 255), Color.FromArgb(18, 18, 30));
            btnUpdate.Location = new Point(125, y); btnUpdate.Width = 105;
            btnUpdate.Click += BtnUpdateProduct_Click;

            y += 45;
            var btnDelete = StyleButton("🗑 Remove", Color.FromArgb(200, 80, 80), Color.White);
            btnDelete.Location = new Point(10, y); btnDelete.Width = 105;
            btnDelete.Click += BtnDeleteProduct_Click;

            var btnClear = StyleButton("Clear", Color.FromArgb(80, 80, 100), Color.White);
            btnClear.Location = new Point(125, y); btnClear.Width = 105;
            btnClear.Click += (s, e) => ClearForm();

            formPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            split.Panel2.Controls.Add(formPanel);

            tab.Controls.Add(split);
            return tab;
        }

        // ─── ORDERS TAB ───────────────────────────────────────────
        private TabPage BuildOrdersTab()
        {
            var tab = new TabPage("  📋  Orders  ") { BackColor = Color.FromArgb(22, 22, 38) };

            dgvOrders = CreateGrid();
            dgvOrders.Columns.AddRange(
                Col("OrderID", "Order #", 70),
                Col("CustomerName", "Customer", 170),
                Col("CustomerEmail", "Email", 170),
                Col("OrderDate", "Date", 130),
                Col("ItemCount", "Items", 55),
                Col("TotalAmount", "Total", 90),
                Col("Status", "Status", 100));
            dgvOrders.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == dgvOrders.Columns["TotalAmount"]?.Index && e.Value != null)
                    e.Value = ((decimal)e.Value).ToString("C");
                if (e.ColumnIndex == dgvOrders.Columns["Status"]?.Index && e.Value != null)
                    e.CellStyle!.ForeColor = e.Value.ToString() == "Completed" ? Color.FromArgb(80, 200, 120) :
                                             e.Value.ToString() == "Pending" ? Color.FromArgb(255, 200, 80) : Color.FromArgb(255, 100, 100);
            };

            var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.FromArgb(25, 25, 42) };

            string[] statuses = { "Pending", "Processing", "Completed", "Cancelled" };
            int bx = 10;
            foreach (var s in statuses)
            {
                var status = s;
                var color = status == "Completed" ? Color.FromArgb(80, 200, 120) :
                            status == "Cancelled" ? Color.FromArgb(200, 80, 80) :
                            status == "Processing" ? Color.FromArgb(100, 200, 255) : Color.FromArgb(255, 200, 80);
                var btn = StyleButton(status, color, Color.FromArgb(18, 18, 30));
                btn.Location = new Point(bx, 5); btn.Width = 115; btn.Height = 32;
                btn.Click += (sv, ev) =>
                {
                    if (dgvOrders.CurrentRow?.DataBoundItem is Order o)
                    {
                        _orderSvc.UpdateStatus(o.OrderID, status);
                        LoadAll();
                        MessageBox.Show($"Order #{o.OrderID} set to '{status}'", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                };
                btnPanel.Controls.Add(btn);
                bx += 120;
            }

            var btnView = StyleButton("📄 View Items", Color.FromArgb(150, 100, 255), Color.White);
            btnView.Location = new Point(bx, 5); btnView.Width = 120; btnView.Height = 32;
            btnView.Click += (s, e) =>
            {
                if (dgvOrders.CurrentRow?.DataBoundItem is Order order)
                {
                    var items = _orderSvc.GetOrderItems(order.OrderID);
                    var info = $"Order #{order.OrderID}  —  {order.CustomerName}\n\n";
                    foreach (var item in items)
                        info += $"  • {item.ProductTitle}  x{item.Quantity}  @ {item.UnitPrice:C}\n";
                    info += $"\n  TOTAL: {order.TotalAmount:C}";
                    MessageBox.Show(info, "Order Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            btnPanel.Controls.Add(btnView);

            tab.Controls.Add(dgvOrders);
            tab.Controls.Add(btnPanel);
            dgvOrders.Dock = DockStyle.Fill;

            return tab;
        }

        // ─── SALES REPORT TAB ─────────────────────────────────────
        private TabPage BuildReportTab()
        {
            var tab = new TabPage("  📊  Sales Report  ") { BackColor = Color.FromArgb(22, 22, 38) };

            dgvReport = CreateGrid();
            dgvReport.Columns.AddRange(
                Col("ProductTitle", "Game Title", 220),
                Col("CategoryName", "Category", 100),
                Col("Platform", "Platform", 110),
                Col("Price", "Price", 80),
                Col("StockQuantity", "Stock", 65),
                Col("TotalSold", "Sold", 65),
                Col("TotalRevenue", "Revenue", 100));
            dgvReport.CellFormatting += (s, e) =>
            {
                var col = e.ColumnIndex;
                if ((col == dgvReport.Columns["Price"]?.Index || col == dgvReport.Columns["TotalRevenue"]?.Index) && e.Value != null)
                    e.Value = ((decimal)e.Value).ToString("C");
            };

            var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.FromArgb(25, 25, 42) };

            var btnRefresh = StyleButton("🔄 Refresh", Color.FromArgb(100, 200, 255), Color.FromArgb(18, 18, 30));
            btnRefresh.Location = new Point(10, 5); btnRefresh.Width = 120;
            btnRefresh.Click += (s, e) => LoadReport();

            var btnExport = StyleButton("💾 Export CSV", Color.FromArgb(80, 200, 120), Color.FromArgb(18, 18, 30));
            btnExport.Location = new Point(140, 5); btnExport.Width = 130;
            btnExport.Click += BtnExportCsv_Click;

            btnPanel.Controls.AddRange(new Control[] { btnRefresh, btnExport });
            tab.Controls.Add(dgvReport);
            tab.Controls.Add(btnPanel);
            dgvReport.Dock = DockStyle.Fill;

            return tab;
        }

        // ─── LOW STOCK TAB ────────────────────────────────────────
        private TabPage BuildLowStockTab()
        {
            var tab = new TabPage("  ⚠️  Low Stock  ") { BackColor = Color.FromArgb(22, 22, 38) };

            dgvLowStock = CreateGrid();
            dgvLowStock.Columns.AddRange(
                Col("Title", "Game Title", 250),
                Col("CategoryName", "Category", 120),
                Col("StockQuantity", "Stock", 80),
                Col("Price", "Price", 90),
                Col("Publisher", "Publisher", 150));
            dgvLowStock.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == dgvLowStock.Columns["StockQuantity"]?.Index && e.Value is int qty)
                    e.CellStyle!.ForeColor = qty == 0 ? Color.Red : Color.FromArgb(255, 150, 50);
                if (e.ColumnIndex == dgvLowStock.Columns["Price"]?.Index && e.Value != null)
                    e.Value = ((decimal)e.Value).ToString("C");
            };

            tab.Controls.Add(dgvLowStock);
            dgvLowStock.Dock = DockStyle.Fill;
            return tab;
        }

        // ─── DATA ─────────────────────────────────────────────────
        private void LoadAll()
        {
            dgvProducts.DataSource = _productSvc.GetAllProducts();
            dgvOrders.DataSource = _orderSvc.GetAllOrders();
            dgvLowStock.DataSource = _productSvc.GetLowStockProducts();

            var cats = _productSvc.GetCategories();
            cboCat.DataSource = cats;
            cboCat.DisplayMember = "CategoryName";
            cboCat.ValueMember = "CategoryID";

            LoadReport();

            int lowCount = _productSvc.GetLowStockProducts().Count;
            if (lowCount > 0) tabs.TabPages[3].Text = $"  ⚠️  Low Stock ({lowCount})  ";
        }

        private void LoadReport() => dgvReport.DataSource = _reportSvc.GetSalesReport();

        // ─── PRODUCT FORM ─────────────────────────────────────────
        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not Product p) return;
            selectedProductID = p.ProductID;
            txtTitle.Text = p.Title;
            if (cboCat.Items.Count > 0)
                cboCat.SelectedValue = p.CategoryID;
            txtPrice.Text = p.Price.ToString("F2");
            txtStock.Text = p.StockQuantity.ToString();
            txtPlatform.Text = p.Platform;
            txtPublisher.Text = p.Publisher;
            txtYear.Text = p.ReleaseYear.ToString();
            txtDesc.Text = p.Description;
            chkAvail.Checked = p.IsAvailable;
        }

        private Product GetFormProduct()
        {
            decimal.TryParse(txtPrice.Text, out decimal price);
            int.TryParse(txtStock.Text, out int stock);
            int.TryParse(txtYear.Text, out int year);
            return new Product
            {
                ProductID = selectedProductID,
                Title = txtTitle.Text.Trim(),
                CategoryID = cboCat.SelectedValue is int cid ? cid : 1,
                Price = price,
                StockQuantity = stock,
                Platform = txtPlatform.Text.Trim(),
                Publisher = txtPublisher.Text.Trim(),
                ReleaseYear = year,
                Description = txtDesc.Text.Trim(),
                IsAvailable = chkAvail.Checked
            };
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            var p = GetFormProduct(); p.ProductID = 0;
            var (ok, msg) = _productSvc.AddProduct(p);
            MessageBox.Show(msg, ok ? "Success" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (ok) { LoadAll(); ClearForm(); }
        }

        private void BtnUpdateProduct_Click(object? sender, EventArgs e)
        {
            if (selectedProductID == 0) { MessageBox.Show("Select a product first.", "No Selection"); return; }
            var p = GetFormProduct();
            var (ok, msg) = _productSvc.UpdateProduct(p);
            MessageBox.Show(msg, ok ? "Updated" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (ok) LoadAll();
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            if (selectedProductID == 0) { MessageBox.Show("Select a product first."); return; }
            var confirm = MessageBox.Show("Remove this product from sale?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes) { _productSvc.DeleteProduct(selectedProductID); LoadAll(); ClearForm(); }
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            var report = _reportSvc.GetSalesReport();
            var csv = _reportSvc.GenerateCsvSalesReport(report);
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"SalesReport_{DateTime.Now:yyyyMMdd_HHmm}.csv");
            File.WriteAllText(path, csv);
            MessageBox.Show($"✅ Saved to Desktop:\n{path}", "Exported!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearForm()
        {
            selectedProductID = 0;
            txtTitle.Clear(); txtPrice.Clear(); txtStock.Clear();
            txtPlatform.Clear(); txtPublisher.Clear(); txtYear.Clear(); txtDesc.Clear();
            chkAvail.Checked = true;
            if (cboCat.Items.Count > 0) cboCat.SelectedIndex = 0;
        }

        // ─── HELPERS ──────────────────────────────────────────────
        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                BackgroundColor = Color.FromArgb(22, 22, 38),
                GridColor = Color.FromArgb(45, 45, 70),
                BorderStyle = BorderStyle.None, RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(40, 40, 65), ForeColor = Color.FromArgb(255, 180, 60), Font = new Font("Segoe UI", 9, FontStyle.Bold) },
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(28, 28, 45), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(80, 60, 20), SelectionForeColor = Color.White },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(32, 32, 52) }
            };
        }

        private static DataGridViewTextBoxColumn Col(string name, string header, int width, bool visible = true) =>
            new() { DataPropertyName = name, HeaderText = header, Width = width, Visible = visible };

        private static Button StyleButton(string text, Color bg, Color fg)
        {
            var b = new Button { Text = text, BackColor = bg, ForeColor = fg, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Height = 35 };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static void StyleInput(TextBox tb)
        {
            tb.BackColor = Color.FromArgb(40, 40, 65);
            tb.ForeColor = Color.White;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 9);
        }
    }
}
