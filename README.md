# TaxEase — GST Invoice & Business Management System

[![Build Status](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![Database](https://img.shields.io/badge/Database-SQL_Server-red.svg)](https://www.microsoft.com/sql-server/)
[![Frontend](https://img.shields.io/badge/Frontend-HTML5_%7C_CSS3_%7C_JS_%7C_Bootstrap-orange.svg)](https://getbootstrap.com/)

**TaxEase** is a clean, fully functional, educational business management and GST invoicing application designed specifically for final-year Computer Science Engineering students preparing for software development roles at **Winman Software India LLP**.

The application demonstrates real-world software product development principles using **C#**, **ASP.NET Core Web API**, **Microsoft SQL Server**, **T-SQL Stored Procedures**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and a responsive **HTML5/CSS3/JavaScript/Bootstrap 5** frontend.

---

## 1. Project Features & Core Modules

- **A. Executive Dashboard**: Real-time stats showing Total Customers, Total Products, Total Invoices, Total Sales Revenue, and Recent Invoices table.
- **B. Customer Management**: Full CRUD operations for business clients with instant live search, contact info, and fictional GSTIN tracking.
- **C. Product & Inventory Management**: Catalog management with HSN codes, unit prices, GST percentage rates (0%, 5%, 12%, 18%, 28%), stock level badges, and filtering.
- **D. Interactive GST Invoice Generator**:
  - Customer selection with instant info preview
  - Dynamic line item rows with live client-side calculations
  - Programmatic backend GST math (Subtotal, Item GSTs, Total GST, Discount deduction, Grand Total)
  - Stock availability check and stock decrement upon invoice generation
  - **Atomic SQL Server Transaction (`SqlTransaction`)** ensuring complete commit or rollback.
- **E. Invoice History & Printable Tax Invoice**: Search, filter by payment status/date, update payment status, and view/print full Indian Tax Invoices.
- **F. Sales & GST Reports**: Revenue metrics (Total Revenue, Total GST Collected, Discount totals) and Top 5 Selling Products analytics.

---

## 2. Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Backend Framework** | C#, ASP.NET Core 8 Web API |
| **Database** | Microsoft SQL Server (T-SQL) |
| **Data Access** | ADO.NET (`Microsoft.Data.SqlClient`) via Stored Procedures |
| **Frontend UI** | HTML5, Vanilla CSS3, JavaScript (ES6 fetch API), Bootstrap 5 |
| **API Docs** | Swagger / OpenAPI |

---

## 3. Project Directory Structure

```
TaxEase/
│
├── backend/                  # ASP.NET Core Web API Project
│   ├── Controllers/          # API Endpoints (Customers, Products, Invoices, Reports, Dashboard)
│   ├── Models/               # Data Transfer Objects & Domain Models
│   ├── Services/             # Business Logic & Validation Services
│   ├── Data/                 # ADO.NET DatabaseHelper & SqlTransaction Execution
│   ├── wwwroot/              # Static Frontend Web Application Files
│   ├── Program.cs            # API Middleware Configuration
│   └── appsettings.json      # Connection String Configuration
│
├── frontend/                 # Source UI Pages, CSS & JS Scripts
│   ├── index.html            # Executive Dashboard
│   ├── customers.html        # Customer Management
│   ├── products.html         # Product Catalog
│   ├── create-invoice.html   # GST Invoice Generator
│   ├── invoices.html         # Invoice History & Printable View Modal
│   ├── reports.html          # Sales & GST Reports
│   ├── css/style.css         # Business Custom Stylesheet
│   └── js/                   # Modular ES6 JavaScript API Callers
│
├── database/                 # SQL Server T-SQL Scripts
│   ├── schema.sql            # Table DDL Definitions & Constraints
│   ├── stored_procedures.sql # All Parameterized Stored Procedures
│   └── sample_data.sql       # Realistic Seed Data (Fictional GSTINs)
│
├── docs/                     # Technical & Interview Documentation
│   ├── DATABASE.md           # Database Schema, ER Diagram & Stored Procedures
│   ├── TESTING.md            # Manual Test Suite & Calculation Verification
│   └── INTERVIEW_PREPARATION.md # In-Depth Interview Q&A for Winman Software
│
└── README.md                 # Project Master Guide
```

---

## 4. Setup & Running Instructions

### Step 1: Database Setup (SQL Server / SSMS)
1. Open **SQL Server Management Studio (SSMS)** or connect to your SQL Server instance (e.g. `(localdb)\mssqllocaldb` or `localhost`).
2. Open and execute `database/schema.sql` to create `TaxEaseDb` and core tables (`Customers`, `Products`, `Invoices`, `InvoiceItems`).
3. Open and execute `database/stored_procedures.sql` to install all stored procedures.
4. Open and execute `database/sample_data.sql` to populate realistic initial business data.

### Step 2: Configure Backend Connection String
Update `backend/appsettings.json` with your SQL Server instance credentials:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaxEaseDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### Step 3: Run the Backend & Frontend Application
Open your terminal in the `backend/` directory:
```bash
cd backend
dotnet run
```
The application will compile and start at `http://localhost:5000` (or `https://localhost:5001`).

Open your web browser and navigate to:
- **Web UI**: `http://localhost:5000`
- **Swagger API Docs**: `http://localhost:5000/swagger`

---

## 5. API Endpoints List

| HTTP Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/api/dashboard/summary` | Fetch dashboard metrics & recent invoices |
| **GET** | `/api/customers` | Fetch all customers (optional `?search=`) |
| **GET** | `/api/customers/{id}` | Fetch customer by ID |
| **POST** | `/api/customers` | Create new customer |
| **PUT** | `/api/customers/{id}` | Update existing customer |
| **DELETE** | `/api/customers/{id}` | Delete customer |
| **GET** | `/api/products` | Fetch all products (optional `?search=` & `?gstFilter=`) |
| **GET** | `/api/products/{id}` | Fetch product by ID |
| **POST** | `/api/products` | Create new product |
| **PUT** | `/api/products/{id}` | Update product |
| **DELETE** | `/api/products/{id}` | Delete product |
| **GET** | `/api/invoices` | Fetch invoice history (optional `?search=`, `?status=`, `?fromDate=`, `?toDate=`) |
| **GET** | `/api/invoices/{id}` | Fetch detailed invoice with line items |
| **POST** | `/api/invoices` | Create new GST invoice with atomic transaction |
| **PUT** | `/api/invoices/{id}/status` | Update payment status (`Paid`, `Unpaid`, `Pending`) |
| **GET** | `/api/reports/sales` | Fetch sales report (optional `?fromDate=` & `?toDate=`) |

---

## 6. Interview Preparation & Documentation

Refer to the dedicated guide in [docs/INTERVIEW_PREPARATION.md](file:///c:/winman/docs/INTERVIEW_PREPARATION.md) for detailed explanations of:
- ADO.NET and Stored Procedures vs ORMs
- Database normalization, primary keys, and foreign keys
- Dynamic GST calculation logic and C# `decimal` precision
- Atomic transaction processing with `SqlTransaction`
- Frontend to Backend API flow
