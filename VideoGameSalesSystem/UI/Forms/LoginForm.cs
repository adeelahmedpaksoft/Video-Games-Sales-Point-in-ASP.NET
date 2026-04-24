// =============================================
// UI - Login Form  (Redesigned — Attractive)
// Split layout: left = project info, right = login/register
// =============================================
using VideoGameSalesSystem.BLL;
using VideoGameSalesSystem.Models;

namespace VideoGameSalesSystem.UI.Forms
{
    public class LoginForm : Form
    {
        private readonly AuthService _auth = new();

        // Login
        private TextBox txtUsername = null!, txtPassword = null!;
        private Label lblLoginMsg = null!;

        // Register
        private TextBox txtRegFullName = null!, txtRegEmail = null!,
                        txtRegUsername = null!, txtRegPassword = null!;
        private Label lblRegMsg = null!;

        // Panels for tab switching
        private Panel panelLogin = null!, panelRegister = null!;
        private Button btnTabLogin = null!, btnTabRegister = null!;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Video Game Sales System — Login";
            Size = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(13, 13, 23);
            Font = new Font("Segoe UI", 9);

            // ── Two-column layout ──
            // Left  = project info panel  (420px wide)
            // Right = login/register form (580px wide)

            BuildLeftPanel();
            BuildRightPanel();
        }

        // ══════════════════════════════════════════════════
        // LEFT PANEL — Project Info & Branding
        // ══════════════════════════════════════════════════
        private void BuildLeftPanel()
        {
            var left = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(400, 640),
                BackColor = Color.FromArgb(18, 20, 42)
            };

            // Gradient-like top accent bar
            var accentTop = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(400, 5),
                BackColor = Color.FromArgb(60, 130, 255)
            };
            left.Controls.Add(accentTop);

            // Glowing logo area
            var logoPanel = new Panel
            {
                Location = new Point(0, 30),
                Size = new Size(400, 110),
                BackColor = Color.Transparent
            };
            var lblEmoji = new Label
            {
                Text = "🎮",
                Location = new Point(155, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 38)
            };
            var lblBrand = new Label
            {
                Text = "VideoGame",
                Location = new Point(80, 65),
                Size = new Size(240, 36),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 175, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblBrand2 = new Label
            {
                Text = "Sales System",
                Location = new Point(80, 97),
                Size = new Size(240, 28),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 130, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };
            logoPanel.Controls.AddRange(new Control[] { lblEmoji, lblBrand, lblBrand2 });
            left.Controls.Add(logoPanel);

            // Divider
            left.Controls.Add(new Panel
            {
                Location = new Point(30, 150),
                Size = new Size(340, 1),
                BackColor = Color.FromArgb(40, 50, 90)
            });

            // Project details
            int y = 165;
            void InfoLine(string icon, string label, string value, Color col)
            {
                left.Controls.Add(new Label
                {
                    Text = $"{icon}  {label}",
                    Location = new Point(30, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 100, 150)
                });
                left.Controls.Add(new Label
                {
                    Text = value,
                    Location = new Point(30, y + 18),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = col
                });
                y += 52;
            }

            InfoLine("📚", "COURSE", "CNIT 450 — Enterprise Application Development", Color.FromArgb(200, 200, 230));
            InfoLine("🏫", "SEMESTER", "Spring 2026", Color.FromArgb(90, 210, 140));
            InfoLine("🏗", "TECHNOLOGY", "C#  ·  .NET 8  ·  WinForms  ·  SQL Server", Color.FromArgb(90, 175, 255));
            InfoLine("🗄", "DATABASE", "VideoGameSalesDB  (SQL Server LocalDB)", Color.FromArgb(255, 185, 60));
            InfoLine("🏛", "PATTERN", "3-Layer: Presentation · BLL · DAL", Color.FromArgb(180, 110, 255));

            // Divider
            left.Controls.Add(new Panel
            {
                Location = new Point(30, y),
                Size = new Size(340, 1),
                BackColor = Color.FromArgb(40, 50, 90)
            });
            y += 12;

            // Roles legend
            left.Controls.Add(new Label
            {
                Text = "👤  SYSTEM ROLES",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 150)
            });
            y += 20;

            void RoleLine(string emoji, string role, string desc, Color c)
            {
                var lbl = new Label
                {
                    Text = $"{emoji}  {role} — {desc}",
                    Location = new Point(30, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8),
                    ForeColor = c
                };
                left.Controls.Add(lbl);
                y += 20;
            }
            RoleLine("🔧", "Administrator", "Manage users, orders & categories", Color.FromArgb(185, 90, 255));
            RoleLine("🏪", "Store Manager", "Manage products, stock & reports", Color.FromArgb(255, 175, 50));
            RoleLine("🛍", "Customer", "Browse games & place orders", Color.FromArgb(80, 200, 255));

            // Bottom version tag
            left.Controls.Add(new Label
            {
                Text = "v1.0  ·  CNIT 450  ·  Spring 2026",
                Location = new Point(0, 610),
                Size = new Size(400, 22),
                Font = new Font("Segoe UI", 7),
                ForeColor = Color.FromArgb(55, 55, 90),
                TextAlign = ContentAlignment.MiddleCenter
            });

            Controls.Add(left);
        }

        // ══════════════════════════════════════════════════
        // RIGHT PANEL — Login & Register
        // ══════════════════════════════════════════════════
        private void BuildRightPanel()
        {
            var right = new Panel
            {
                Location = new Point(400, 0),
                Size = new Size(600, 640),
                BackColor = Color.FromArgb(13, 13, 23)
            };

            // Top accent
            right.Controls.Add(new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(600, 5),
                BackColor = Color.FromArgb(45, 200, 110)
            });

            // Welcome text
            right.Controls.Add(new Label
            {
                Text = "Welcome Back",
                Location = new Point(50, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White
            });
            right.Controls.Add(new Label
            {
                Text = "Sign in to your account or create a new one",
                Location = new Point(50, 72),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 145)
            });

            // Custom tab buttons
            var tabBar = new Panel
            {
                Location = new Point(50, 105),
                Size = new Size(500, 40),
                BackColor = Color.FromArgb(20, 20, 38)
            };

            btnTabLogin = MakeTabBtn("  Login  ", 0);
            btnTabLogin.Size = new Size(250, 40); btnTabLogin.Location = new Point(0, 0);

            btnTabRegister = MakeTabBtn("  Create Account  ", 1);
            btnTabRegister.Size = new Size(250, 40); btnTabRegister.Location = new Point(250, 0);

            tabBar.Controls.AddRange(new Control[] { btnTabLogin, btnTabRegister });
            right.Controls.Add(tabBar);

            // Build login and register panels
            panelLogin = BuildLoginPanel(right);
            panelRegister = BuildRegisterPanel(right);

            right.Controls.Add(panelLogin);
            right.Controls.Add(panelRegister);

            Controls.Add(right);
            ShowTab(0);
        }

        private Button MakeTabBtn(string text, int idx)
        {
            var b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.FromArgb(100, 100, 145)
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => ShowTab(idx);
            return b;
        }

        private void ShowTab(int idx)
        {
            panelLogin.Visible = idx == 0;
            panelRegister.Visible = idx == 1;
            btnTabLogin.BackColor = idx == 0 ? Color.FromArgb(13, 13, 23) : Color.FromArgb(20, 20, 38);
            btnTabLogin.ForeColor = idx == 0 ? Color.White : Color.FromArgb(100, 100, 145);
            btnTabRegister.BackColor = idx == 1 ? Color.FromArgb(13, 13, 23) : Color.FromArgb(20, 20, 38);
            btnTabRegister.ForeColor = idx == 1 ? Color.White : Color.FromArgb(100, 100, 145);
        }

        // ── LOGIN PANEL ───────────────────────────────────
        private Panel BuildLoginPanel(Panel parent)
        {
            var p = new Panel
            {
                Location = new Point(50, 155),
                Size = new Size(500, 440),
                BackColor = Color.Transparent
            };

            int y = 15;

            p.Controls.Add(FieldLabel("Username", y)); y += 22;
            txtUsername = Field(p, y, false); y += 52;

            p.Controls.Add(FieldLabel("Password", y)); y += 22;
            txtPassword = Field(p, y, true); y += 60;

            // Login button
            var btnLogin = new Button
            {
                Text = "SIGN IN  →",
                Location = new Point(0, y),
                Size = new Size(500, 48),
                BackColor = Color.FromArgb(45, 120, 230),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 140, 255);
            btnLogin.Click += BtnLogin_Click;
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
            p.Controls.Add(btnLogin);
            y += 58;

            lblLoginMsg = new Label
            {
                Location = new Point(0, y),
                Size = new Size(500, 26),
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            p.Controls.Add(lblLoginMsg);
            y += 35;

            // Divider + demo creds
            p.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(500, 1), BackColor = Color.FromArgb(30, 30, 55) });
            y += 14;

            p.Controls.Add(new Label
            {
                Text = "— Demo Accounts —",
                Location = new Point(0, y),
                Size = new Size(500, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 100),
                TextAlign = ContentAlignment.MiddleCenter
            });
            y += 24;

            void DemoRow(string emoji, string role, string user, string pass, Color c)
            {
                var lbl = new Label
                {
                    Text = $"{emoji}  {role}:   {user}  /  {pass}",
                    Location = new Point(0, y),
                    Size = new Size(500, 20),
                    Font = new Font("Segoe UI", 8, FontStyle.Bold),
                    ForeColor = c,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };
                // Click to auto-fill
                lbl.Click += (s, e) => { txtUsername.Text = user; txtPassword.Text = pass; };
                p.Controls.Add(lbl);
                y += 22;
            }

            DemoRow("🔧", "Admin", "admin", "admin123", Color.FromArgb(185, 90, 255));
            DemoRow("🏪", "Manager", "manager1", "manager123", Color.FromArgb(255, 175, 50));
            DemoRow("🛍", "Customer", "customer1", "123", Color.FromArgb(80, 200, 255));

            p.Controls.Add(new Label
            {
                Text = "💡 Click any row above to auto-fill credentials",
                Location = new Point(0, y),
                Size = new Size(500, 18),
                Font = new Font("Segoe UI", 7, FontStyle.Italic),
                ForeColor = Color.FromArgb(50, 50, 80),
                TextAlign = ContentAlignment.MiddleCenter
            });

            return p;
        }

        // ── REGISTER PANEL ────────────────────────────────
        private Panel BuildRegisterPanel(Panel parent)
        {
            var p = new Panel
            {
                Location = new Point(50, 155),
                Size = new Size(500, 440),
                BackColor = Color.Transparent,
                Visible = false
            };

            int y = 15;

            p.Controls.Add(FieldLabel("Full Name", y)); y += 22;
            txtRegFullName = Field(p, y, false); y += 52;

            p.Controls.Add(FieldLabel("Email Address", y)); y += 22;
            txtRegEmail = Field(p, y, false); y += 52;

            p.Controls.Add(FieldLabel("Username", y)); y += 22;
            txtRegUsername = Field(p, y, false); y += 52;

            p.Controls.Add(FieldLabel("Password", y)); y += 22;
            txtRegPassword = Field(p, y, true); y += 60;

            var btnReg = new Button
            {
                Text = "CREATE ACCOUNT  →",
                Location = new Point(0, y),
                Size = new Size(500, 48),
                BackColor = Color.FromArgb(35, 165, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 190, 100);
            btnReg.Click += BtnRegister_Click;
            p.Controls.Add(btnReg);
            y += 58;

            lblRegMsg = new Label
            {
                Location = new Point(0, y),
                Size = new Size(500, 26),
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            p.Controls.Add(lblRegMsg);

            return p;
        }

        // ── ACTIONS ───────────────────────────────────────
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblLoginMsg.Text = "";
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblLoginMsg.ForeColor = Color.FromArgb(255, 100, 100);
                lblLoginMsg.Text = "⚠  Please enter username and password.";
                return;
            }

            var user = _auth.Login(txtUsername.Text, txtPassword.Text);
            if (user == null)
            {
                lblLoginMsg.ForeColor = Color.FromArgb(255, 100, 100);
                lblLoginMsg.Text = "❌  Invalid username or password.";
                return;
            }

            Session.CurrentUser = user;
            Hide();

            Form dashboard = user.RoleName switch
            {
                "Administrator" => new AdminDashboard(),
                "StoreManager" => new ManagerDashboard(),
                _ => new CustomerDashboard()
            };

            dashboard.FormClosed += (s, args) =>
            {
                txtPassword.Clear();
                lblLoginMsg.Text = "";
                Show();
            };
            dashboard.Show();
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            var (ok, msg) = _auth.Register(
                txtRegUsername.Text, txtRegPassword.Text,
                txtRegFullName.Text, txtRegEmail.Text);

            lblRegMsg.ForeColor = ok ? Color.FromArgb(60, 210, 110) : Color.FromArgb(255, 100, 100);
            lblRegMsg.Text = (ok ? "✅  " : "❌  ") + msg;

            if (ok)
            {
                txtRegUsername.Clear(); txtRegPassword.Clear();
                txtRegFullName.Clear(); txtRegEmail.Clear();
                ShowTab(0);
                lblLoginMsg.ForeColor = Color.FromArgb(60, 210, 110);
                lblLoginMsg.Text = "✅  Account created! Please log in.";
            }
        }

        // ── HELPERS ───────────────────────────────────────
        private static Label FieldLabel(string text, int y) => new Label
        {
            Text = text,
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(150, 150, 190)
        };

        private static TextBox Field(Panel parent, int y, bool password)
        {
            var tb = new TextBox
            {
                Location = new Point(0, y),
                Size = new Size(500, 32),
                BackColor = Color.FromArgb(22, 22, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = password
            };
            parent.Controls.Add(tb);
            return tb;
        }
    }
}