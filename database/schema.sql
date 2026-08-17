-- ====================================================================
-- TaxEase — GST Invoice & Business Management System
-- Database Schema Definition (SQL Server)
-- ====================================================================

-- 1. Create Database if it does not exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TaxEaseDb')
BEGIN
    CREATE DATABASE TaxEaseDb;
END
GO

USE TaxEaseDb;
GO

-- Drop tables if re-running script (Order matters due to Foreign Keys)
IF OBJECT_ID('dbo.InvoiceItems', 'U') IS NOT NULL DROP TABLE dbo.InvoiceItems;
IF OBJECT_ID('dbo.Invoices', 'U') IS NOT NULL DROP TABLE dbo.Invoices;
IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL DROP TABLE dbo.Customers;
GO

-- ====================================================================
-- 2. Customers Table
-- ====================================================================
CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    Address NVARCHAR(255) NULL,
    GSTIN NVARCHAR(15) NULL, -- Fictional/Sample GSTIN format (e.g., 29ABCDE1234F1Z5)
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ====================================================================
-- 3. Products Table
-- ====================================================================
CREATE TABLE dbo.Products (
    ProductId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL,
    HSNCode NVARCHAR(20) NOT NULL, -- Note: HSN Code is NOT constrained UNIQUE (multiple products can share HSN)
    Price DECIMAL(18,2) NOT NULL CONSTRAINT CHK_Product_Price CHECK (Price >= 0),
    GSTPercentage DECIMAL(5,2) NOT NULL CONSTRAINT CHK_Product_GST CHECK (GSTPercentage IN (0, 5, 12, 18, 28)),
    StockQuantity INT NOT NULL DEFAULT 0 CONSTRAINT CHK_Product_Stock CHECK (StockQuantity >= 0),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ====================================================================
-- 4. Invoices Table
-- ====================================================================
CREATE TABLE dbo.Invoices (
    InvoiceId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,
    CustomerId INT NOT NULL,
    InvoiceDate DATETIME NOT NULL DEFAULT GETDATE(),
    SubTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    GSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    GrandTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Unpaid' CONSTRAINT CHK_Invoice_Status CHECK (PaymentStatus IN ('Paid', 'Unpaid', 'Pending')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Invoices_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
);
GO

-- ====================================================================
-- 5. InvoiceItems Table
-- ====================================================================
CREATE TABLE dbo.InvoiceItems (
    InvoiceItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    InvoiceId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CONSTRAINT CHK_InvoiceItem_Qty CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NOT NULL CONSTRAINT CHK_InvoiceItem_UnitPrice CHECK (UnitPrice >= 0),
    GSTPercentage DECIMAL(5,2) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_InvoiceItems_Invoices FOREIGN KEY (InvoiceId) REFERENCES dbo.Invoices(InvoiceId) ON DELETE CASCADE,
    CONSTRAINT FK_InvoiceItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
);
GO
