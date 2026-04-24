# 🎮 Video Game Sales System
## CNIT 450 - Enterprise Application Development | Spring 2026

---

## ✅ SETUP INSTRUCTIONS (Read Carefully!)

---

### STEP 1 — Run the SQL Script in SSMS

1. Open **SQL Server Management Studio 22** (SSMS)
2. Connect to your SQL Server (use "localhost" or your computer name)
3. Click **File → Open → File...**
4. Browse to and open `Database_Setup.sql`
5. Click the **▶ Execute** button (or press F5)
6. You should see: *"Database setup completed successfully!"* in the Messages tab
7. Refresh the Object Explorer — you should now see **VideoGameSalesDB**

---

### STEP 2 — Open the Project in Visual Studio 2026

1. Open **Visual Studio 2026**
2. Click **"Open a project or solution"**
3. Browse to the folder you extracted and open: `VideoGameSalesSystem.sln`
4. Wait for the project to load

---

### STEP 3 — Restore NuGet Packages

1. In Visual Studio, go to **Tools → NuGet Package Manager → Package Manager Console**
2. Type: `dotnet restore`  and press Enter  
   *(OR right-click the project in Solution Explorer → "Restore NuGet Packages")*
3. Wait for packages to download:
   - `Microsoft.Data.SqlClient` (SQL Server connection)
   - `BCrypt.Net-Next` (password hashing)

---

### STEP 4 — Check the Connection String

1. In Solution Explorer, open `App.config`
2. Find this line:
   ```
   Server=localhost;Database=VideoGameSalesDB;Trusted_Connection=True;TrustServerCertificate=True;
   ```
3. If your SQL Server has a different name, change `localhost` to your server name.
   - Common names: `localhost`, `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB`, `YOURPC\SQLEXPRESS`
   - To find your server name: Open SSMS and check what you typed in the "Server name" box

---

### STEP 5 — Build and Run

1. Press **F5** (or click the green ▶ Run button)
2. The application should launch and show the Login screen

---

## 🔐 Default Login Accounts

| Role | Username | Password |
|------|----------|----------|
| Administrator | `admin` | `admin123` |
| Store Manager | `manager1` | `manager123` |
| Customer | `customer1` | `123` |

---

## 🗂 Project Structure

```
VideoGameSalesSystem/
├── Database_Setup.sql          ← Run this FIRST in SSMS
├── VideoGameSalesSystem.sln    ← Open this in Visual Studio
└── VideoGameSalesSystem/
    ├── Models/
    │   └── Models.cs           ← Domain classes (User, Product, Order, etc.)
    ├── DAL/
    │   ├── DatabaseHelper.cs   ← DB connection
    │   ├── UserDAL.cs          ← User data access
    │   ├── ProductDAL.cs       ← Product data access
    │   └── OrderDAL.cs         ← Order & Report data access
    ├── BLL/
    │   └── Services.cs         ← Business logic (Auth, Product, Order, Report)
    ├── UI/Forms/
    │   ├── LoginForm.cs        ← Login + Registration
    │   ├── CustomerDashboard.cs← Browse, Cart, Orders
    │   ├── ManagerDashboard.cs ← Products, Orders, Reports, Low Stock
    │   └── AdminDashboard.cs   ← Users, Categories, Dashboard Stats
    ├── Program.cs              ← Entry point
    └── App.config              ← Connection string (edit if needed)
```

---

## 🏗 Architecture (3-Layer)

| Layer | Folder | Responsibility |
|-------|--------|----------------|
| **Presentation** | UI/Forms/ | Windows Forms — what users see |
| **Business Logic** | BLL/ | Validation, rules, calculations |
| **Data Access** | DAL/ | SQL queries, database operations |
| **Models** | Models/ | Shared domain objects |

---

## 🛠 Troubleshooting

**"Cannot connect to SQL Server"**
- Make sure SQL Server service is running (check Windows Services)
- Try changing `Server=localhost` to `Server=.\SQLEXPRESS` in App.config

**"Database not found"**
- Run `Database_Setup.sql` in SSMS first

**NuGet package errors**
- Right-click solution → "Restore NuGet Packages"
- Or: Tools → NuGet Package Manager → Package Manager Console → `dotnet restore`

**Build errors about .NET 8**
- Make sure .NET 8 SDK is installed (download from https://dot.net)

---

## 📋 Features Summary

### Customer
- Browse all available games with search & filter
- Add games to cart, adjust quantities
- Place orders (auto-reduces stock)
- View personal order history with details

### Store Manager
- Add / Edit / Remove video game products
- Manage pricing, stock, categories
- View and update ALL customer orders (Pending → Processing → Completed)
- Sales performance reports
- Low stock alerts (highlighted in orange/red)
- Export sales report to CSV

### Administrator
- View system dashboard (total revenue, orders, products, users)
- Manage all user accounts (enable/disable, change roles)
- Add product categories

---

*CNIT 450 | Spring 2026 | Enterprise Application Development*
