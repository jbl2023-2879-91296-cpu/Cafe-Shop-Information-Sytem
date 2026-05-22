# BrewBlush — Cafe Shop Information System

A Windows Forms desktop application built with **C# (.NET 10)** and **MySQL** for managing cafe operations including user authentication, transactions, inventory, and report generation.

---

## Requirements

| Requirement | Version |
|---|---|
| .NET SDK | 10.0 or later |
| MySQL Server | 8.0 or later |
| MySQL Workbench | Any recent version |
| Visual Studio / Kiro / VS Code | Any |

---

## Setup Instructions

### 1. Clone or open the project

Open the folder containing `Graphical User Interface.sln`.

### 2. Set up the database

Open **MySQL Workbench**, connect to your MySQL server, and run the following scripts **in order**:

**Step 1 — Create users table and default admin account:**
```
cafe_shop_users.sql
```

**Step 2 — Create transaction tables (orders extension, restock, daily sales):**
```
cafe_shop_transactions.sql
```

**Step 3 — Load the original cafe schema (customers, products, inventory, orders):**
```
cafe_shop-Triggers.sql
```

To run a script in Workbench: `File → Open SQL Script → select the file → click ⚡`

### 3. Configure the database connection

Open `CafeShopInformationSystem/DatabaseConnection.cs` and update the credentials:

```csharp
private const string Server   = "localhost";
private const string Database = "cafe_shop";
private const string User     = "root";
private const string Password = "your_password_here";
private const uint   Port     = 3306;
```

### 4. Run the application

In a terminal inside the project folder:

```bash
dotnet run --project "CafeShopInformationSystem"
```

Or open `Graphical User Interface.sln` in Visual Studio and press **F5**.

---

## Default Login

| Field | Value |
|---|---|
| Username | `admin` |
| Password | `cafe123` |

---

## Features

### User Authentication
- Login with username and password (SHA-256 hashed)
- Inactive accounts are blocked at login
- Enter key submits the login form

### Password Recovery
- Two-step recovery: verify identity via security question, then reset password
- Minimum 6-character password with confirmation field

### User Management *(Admin / Manager only)*
- **Add Account** — username, full name, email, password, role, security question
- **Update Account** — click any row to load it for editing
- **Activate / Deactivate** — toggle account status with confirmation
- **Account List / Search** — live search by username or full name

---

## Primary Transactions

### 1. Customer Order Transaction
- Select customer from database
- Add menu items with quantity (duplicate items merge automatically)
- Running order total with payment method selection (Cash, Card, GCash, Maya)
- Change calculator
- Saves order and order items in a single MySQL transaction

### 2. Inventory Restocking Transaction
- Select product (shows current stock level)
- Enter supplier name, quantity, unit cost, restock date
- Auto-calculates total cost
- Updates `inventory.stock_qty` atomically with the restock record
- Restock history grid on the right panel

### 3. Daily Sales Transaction
- Manual entry or **Auto-fill from Orders** (pulls today's completed orders)
- Gross sales, discounts, net sales calculation
- Payment breakdown: Cash, Card, GCash/Maya
- Uses `ON DUPLICATE KEY UPDATE` — re-saving the same date updates it
- Daily sales history grid on the right panel

---

## Report Generation

Open **Report Generator** from the dashboard sidebar.

| Report | Data Source |
|---|---|
| Customer Order Report | `orders` joined with `customers` |
| Inventory Restocking Report | `restock_transactions` joined with `products` |
| Daily Sales Report | `daily_sales` table |

- Filter by date range
- Preview in DataGridView
- **Export to Excel (.xlsx)** via ClosedXML

### Excel Export Format
- **Sheet 1 — Report Data**
  - Cafe name and system header
  - Report title and date range
  - Styled data table with alternating row colors
  - Totals row for numeric columns
  - Signature placeholder for authorized user
- **Sheet 2 — Chart**
  - Summary data table ready for charting
  - Instructions to insert chart in Excel
  - Totals row

---

## Project Structure

```
Graphical User Interface.sln
├── cafe_shop-Triggers.sql          # Original cafe schema with seed data
├── cafe_shop_users.sql             # Users table + default admin account
├── cafe_shop_transactions.sql      # Restock and daily sales tables
└── CafeShopInformationSystem/
    ├── Program.cs                  # Entry point
    ├── DatabaseConnection.cs       # Public MySQL connection class
    ├── AppTheme.cs                 # Colors, fonts, shared UI helpers
    ├── CafeShopData.cs             # SQL file parser for dashboard data
    ├── LoginForm.cs                # Authentication
    ├── PasswordRecoveryForm.cs     # Two-step password reset
    ├── DashboardForm.cs            # Main hub with sidebar navigation
    ├── UserManagementForm.cs       # Account CRUD + activate/deactivate
    ├── CustomerOrderForm.cs        # Transaction 1 — Customer orders
    ├── InventoryRestockForm.cs     # Transaction 2 — Inventory restocking
    ├── DailySalesForm.cs           # Transaction 3 — Daily sales
    ├── ReportGeneratorForm.cs      # Reports + Excel export
    ├── AboutProgramForm.cs         # System info
    └── CafeShopInformationSystem.csproj
```

---

## NuGet Packages

| Package | Version | Purpose |
|---|---|---|
| MySql.Data | 9.3.0 | MySQL database connectivity |
| ClosedXML | 0.104.2 | Excel (.xlsx) report export |

---

## Database Schema

| Table | Purpose |
|---|---|
| `users` | Authentication and account management |
| `customers` | Customer records |
| `products` | Menu items with pricing |
| `inventory` | Stock quantities and reorder levels |
| `orders` | Customer orders with payment details |
| `order_items` | Line items per order |
| `restock_transactions` | Supplier deliveries and stock additions |
| `daily_sales` | Daily sales summaries |

---

## Roles

| Role | Access |
|---|---|
| Admin | All features including User Management |
| Manager | All features including User Management |
| Staff | Transactions and reports |
| Cashier | Transactions and reports |

---

## Notes

- The `DatabaseConnection` class is **public** — all forms use `DatabaseConnection.GetConnection()` to obtain a connection
- All passwords and security answers are stored as **SHA-256 hashes** — never plain text
- All SQL queries use **parameterized parameters** to prevent SQL injection
- The dashboard also reads `cafe_shop-Triggers.sql` directly for the schema snapshot panel
