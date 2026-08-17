# Database Architecture & Design Document — TaxEase

## Overview
**TaxEase** utilizes **Microsoft SQL Server** as its relational database management system (RDBMS). The database design adheres to 3rd Normal Form (3NF), ensuring data integrity, elimination of redundant customer/product data, and strict enforcing of relational constraints via Foreign Keys.

---

## Entity Relationship & Table Specifications

```mermaid
erDiagram
    CUSTOMERS ||--o{ INVOICES : places
    INVOICES ||--|{ INVOICE_ITEMS : contains
    PRODUCTS ||--o{ INVOICE_ITEMS : referenced_in

    CUSTOMERS {
        int CustomerId PK
        string CustomerName
        string Phone
        string Email
        string Address
        string GSTIN
        datetime CreatedAt
    }

    PRODUCTS {
        int ProductId PK
        string ProductName
        string Description
        string HSNCode
        decimal Price
        decimal GSTPercentage
        int StockQuantity
        datetime CreatedAt
    }

    INVOICES {
        int InvoiceId PK
        string InvoiceNumber UK
        int CustomerId FK
        datetime InvoiceDate
        decimal SubTotal
        decimal GSTAmount
        decimal Discount
        decimal GrandTotal
        string PaymentStatus
        datetime CreatedAt
    }

    INVOICE_ITEMS {
        int InvoiceItemId PK
        int InvoiceId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
        decimal GSTPercentage
        decimal TotalAmount
    }
```

---

### 1. `Customers` Table
Stores business client information and sample GSTIN credentials.

| Column Name | Data Type | Nullable | Constraints | Description |
| :--- | :--- | :--- | :--- | :--- |
| `CustomerId` | `INT` | NO | `PRIMARY KEY`, `IDENTITY(1,1)` | Auto-increment unique customer identifier |
| `CustomerName` | `NVARCHAR(100)` | NO | None | Name of the customer business |
| `Phone` | `NVARCHAR(20)` | NO | None | Contact phone number |
| `Email` | `NVARCHAR(100)` | YES | None | Optional contact email |
| `Address` | `NVARCHAR(255)` | YES | None | Physical billing address |
| `GSTIN` | `NVARCHAR(15)` | YES | None | Fictional/Sample 15-character GSTIN |
| `CreatedAt` | `DATETIME` | NO | `DEFAULT GETDATE()` | Record creation timestamp |

---

### 2. `Products` Table
Stores product catalog, stock inventory, unit prices, and GST percentage tiers.

| Column Name | Data Type | Nullable | Constraints | Description |
| :--- | :--- | :--- | :--- | :--- |
| `ProductId` | `INT` | NO | `PRIMARY KEY`, `IDENTITY(1,1)` | Auto-increment unique product identifier |
| `ProductName` | `NVARCHAR(100)` | NO | None | Name of the item |
| `Description` | `NVARCHAR(255)` | YES | None | Optional product description |
| `HSNCode` | `NVARCHAR(20)` | NO | None | Harmonized System of Nomenclature code |
| `Price` | `DECIMAL(18,2)` | NO | `CHECK (Price >= 0)` | Base unit price excluding GST |
| `GSTPercentage` | `DECIMAL(5,2)` | NO | `CHECK (IN (0, 5, 12, 18, 28))` | Applicable GST percentage rate |
| `StockQuantity` | `INT` | NO | `CHECK (StockQuantity >= 0)` | Available stock inventory |
| `CreatedAt` | `DATETIME` | NO | `DEFAULT GETDATE()` | Record creation timestamp |

> [!NOTE]
> **HSN Code Design**: `HSNCode` is deliberately NOT set to `UNIQUE` because multiple items in the same tax slab/category legally share the same HSN code in India (e.g. all computer peripherals share HSN 8471).

---

### 3. `Invoices` Table
Stores tax invoice headers with calculated financial totals and payment status.

| Column Name | Data Type | Nullable | Constraints | Description |
| :--- | :--- | :--- | :--- | :--- |
| `InvoiceId` | `INT` | NO | `PRIMARY KEY`, `IDENTITY(1,1)` | Auto-increment unique invoice identifier |
| `InvoiceNumber` | `NVARCHAR(50)` | NO | `UNIQUE` | Unique invoice code (e.g. `INV-2026-001`) |
| `CustomerId` | `INT` | NO | `FOREIGN KEY (Customers)` | References `Customers(CustomerId)` |
| `InvoiceDate` | `DATETIME` | NO | `DEFAULT GETDATE()` | Date invoice was issued |
| `SubTotal` | `DECIMAL(18,2)` | NO | `DEFAULT 0` | Sum of item base prices before GST |
| `GSTAmount` | `DECIMAL(18,2)` | NO | `DEFAULT 0` | Total GST amount collected |
| `Discount` | `DECIMAL(18,2)` | NO | `DEFAULT 0` | Total discount granted |
| `GrandTotal` | `DECIMAL(18,2)` | NO | `DEFAULT 0` | `SubTotal + GSTAmount - Discount` |
| `PaymentStatus` | `NVARCHAR(20)` | NO | `CHECK (IN ('Paid', 'Unpaid', 'Pending'))` | Current payment state |
| `CreatedAt` | `DATETIME` | NO | `DEFAULT GETDATE()` | Record creation timestamp |

---

### 4. `InvoiceItems` Table
Stores individual line items linked to an invoice and product.

| Column Name | Data Type | Nullable | Constraints | Description |
| :--- | :--- | :--- | :--- | :--- |
| `InvoiceItemId` | `INT` | NO | `PRIMARY KEY`, `IDENTITY(1,1)` | Auto-increment line item identifier |
| `InvoiceId` | `INT` | NO | `FOREIGN KEY (Invoices) ON DELETE CASCADE` | References `Invoices(InvoiceId)` |
| `ProductId` | `INT` | NO | `FOREIGN KEY (Products)` | References `Products(ProductId)` |
| `Quantity` | `INT` | NO | `CHECK (Quantity > 0)` | Quantity purchased |
| `UnitPrice` | `DECIMAL(18,2)` | NO | `CHECK (UnitPrice >= 0)` | Price per unit at purchase time |
| `GSTPercentage` | `DECIMAL(5,2)` | NO | None | Fixed GST rate at purchase time |
| `TotalAmount` | `DECIMAL(18,2)` | NO | None | Line Total including GST |

---

## Stored Procedures Reference

Database operations are executed through SQL Server Stored Procedures using parameterized execution:

1. **Customer Procedures**:
   - `sp_GetCustomers`: Retrieves customer records filtered by optional search keyword.
   - `sp_GetCustomerById`: Fetches single customer by Primary Key.
   - `sp_AddCustomer`: Inserts new customer and returns `SCOPE_IDENTITY()`.
   - `sp_UpdateCustomer`: Updates customer contact/GSTIN details.
   - `sp_DeleteCustomer`: Safely deletes customer if no associated invoices exist.

2. **Product Procedures**:
   - `sp_GetProducts`: Retrieves products filtered by search or GST percentage slab.
   - `sp_GetProductById`: Fetches single product details.
   - `sp_AddProduct`: Inserts product into inventory.
   - `sp_UpdateProduct`: Updates price, stock, or tax slab.
   - `sp_DeleteProduct`: Prevents deletion if product was purchased in prior invoices.

3. **Invoice & Transaction Procedures**:
   - `sp_CreateInvoiceHeader`: Inserts invoice header record.
   - `sp_AddInvoiceItem`: Inserts invoice line item and automatically decrements stock inventory (`UPDATE Products SET StockQuantity = StockQuantity - @Quantity`).
   - `sp_GetInvoices`: Performs `INNER JOIN dbo.Customers` to list invoices with customer names, filtered by status/date.
   - `sp_GetInvoiceById`: Returns 2 result sets (Header + Line items joined with Products).

4. **Reporting Procedures**:
   - `sp_GetDashboardSummary`: Aggregates total customers, products, invoices, and sales using `COUNT()` and `SUM()`.
   - `sp_GetSalesReport`: Generates revenue summary and top 5 selling products using `GROUP BY`, `SUM()`, and `ORDER BY TotalQuantitySold DESC`.

---

## Transactional Integrity & Atomic Commit
When an invoice is generated via `InvoiceService.CreateInvoice`, ADO.NET initiates an explicit SQL Server transaction:

```csharp
using var connection = _dbHelper.GetConnection();
using var transaction = connection.BeginTransaction();

try {
    // 1. Insert Invoice Header (sp_CreateInvoiceHeader)
    // 2. Insert Items & Decrement Stock (sp_AddInvoiceItem)
    transaction.Commit(); // Commit all changes atomically
} catch {
    transaction.Rollback(); // Undo everything if any error occurs
    throw;
}
```
This guarantees that an invoice is never left partially created or with incorrect inventory levels.
