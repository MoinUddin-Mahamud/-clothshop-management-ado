<h1 align="center">
  <img src="ClothShop-ManagementSys/Resources/log.PNG" alt="One Fashion Logo" width="80"/><br/>
  One Fashion — Cloth Shop Management System
</h1>

<p align="center">
  A Windows Forms desktop application built with <strong>C# (.NET Framework 4.8)</strong> and <strong>SQL Server</strong> for managing a clothing retail shop — orders, inventory, customers, and reports.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Windows-blue?logo=windows" />
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-purple?logo=dotnet" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-red?logo=microsoftsqlserver" />
  <img src="https://img.shields.io/badge/ADO.NET-Data%20Access-blueviolet" />
  <img src="https://img.shields.io/badge/Reports-Crystal%20Reports-orange" />
  <img src="https://img.shields.io/badge/License-MIT-green" />
</p>

---

## 📸 Features

| Module | Description |
|---|---|
| 🔐 **Login** | Secure login via `sp_LoginUser` stored procedure with SHA2-256 hashed passwords |
| 🗂️ **Category** | Add, update, delete product categories |
| 👕 **Products** | Full CRUD with image upload, size, color, stock quantity |
| 👤 **Customers** | Manage customer records with phone, email, address |
| 🛒 **Order Management** | Master-detail order entry — add multiple products per order, live stock check, place/delete orders |
| 📊 **Reports (Grid)** | Sales, Stock and Customer reports with date filter, summary bar, and CSV export |
| 🖨️ **Crystal Reports** | Printable branded reports with logo and company name |

---

## 🖥️ Tech Stack

- **Language:** C# (.NET Framework 4.8)
- **UI:** Windows Forms (WinForms)
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
- **Reports:** SAP Crystal Reports for Visual Studio
- **IDE:** Visual Studio 2022

---

## 🗄️ Database Schema

```
Users            — login accounts (hashed passwords)
ClothCategory    — product categories
ClothProduct     — products (size, color, price, stock)
Customer         — customer records
Sales            — order header (customer, date, total, status)
SalesDetails     — order line items (product, qty, price)
Payment          — payment records (Cash / Card / bKash)
StockLog         — audit trail for stock changes
```

**Key Views:**
- `vw_SalesReport` — joined sales data for reporting
- `vw_CustomerSalesHistory` — per-customer order totals
- `vw_LowStock` — products with stock < 10 units

**Key Stored Procedures:**
- `sp_LoginUser` — secure login with password hash check
- `sp_AddSale` — insert sale with OUTPUT for new SaleId
- `sp_RestockProduct` — add stock with audit log entry

---

## 📁 Project Structure

```
ClothShop_v2/
├── ClothShop-ManagementSys/
│   ├── Forms/
│   │   ├── Authentication_Form.cs   # Login screen
│   │   ├── CategoryForm.cs          # Category CRUD
│   │   ├── CustomerForm.cs          # Customer CRUD
│   │   ├── ProductForm.cs           # Product CRUD + image
│   │   ├── OrderManagement.cs       # Master-detail order entry
│   │   └── ReportForm.cs            # Grid-based reports + CSV export
│   ├── Reports/
│   │   ├── CrystalReport1.rpt       # Crystal Report template
│   │   └── MyReport.cs              # Crystal Report viewer form
│   ├── Resources/
│   │   └── log.PNG                  # Company logo
│   ├── Properties/
│   │   └── Resources.Designer.cs    # Auto-generated resource class
│   ├── DataAccess.cs                # ADO.NET helper (Query / Execute / Scalar)
│   ├── Session.cs                   # Logged-in user state
│   ├── MainForm.cs                  # Dashboard + navigation menu
│   └── App.config                   # Connection string config
├── ClothShop_Sql_Improved.sql       # Full DB setup script
└── README.md
```

---

## 🔑 Default Login Credentials

| Username | Password | Role |
|---|---|---|
| `Moin` | `Moin123` | Admin |
| `admin2` | `Admin@123` | Admin |
| `manager1` | `Manager@123` | Manager |
| `staff1` | `Staff@123` | Staff |

---

## 📄 License

This project is licensed under the **MIT License** — free to use, modify and distribute.

---

<p align="center">Made with ❤️ — One Fashion Cloth Shop Management System</p>