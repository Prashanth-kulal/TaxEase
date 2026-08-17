-- ====================================================================
-- TaxEase — GST Invoice & Business Management System
-- Stored Procedures Definition (SQL Server)
-- ====================================================================

USE TaxEaseDb;
GO

-- Helper macro to safely drop SPs before creation
IF OBJECT_ID('dbo.sp_GetCustomers', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetCustomers;
IF OBJECT_ID('dbo.sp_GetCustomerById', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetCustomerById;
IF OBJECT_ID('dbo.sp_AddCustomer', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AddCustomer;
IF OBJECT_ID('dbo.sp_UpdateCustomer', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_UpdateCustomer;
IF OBJECT_ID('dbo.sp_DeleteCustomer', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_DeleteCustomer;

IF OBJECT_ID('dbo.sp_GetProducts', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetProducts;
IF OBJECT_ID('dbo.sp_GetProductById', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetProductById;
IF OBJECT_ID('dbo.sp_AddProduct', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AddProduct;
IF OBJECT_ID('dbo.sp_UpdateProduct', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_UpdateProduct;
IF OBJECT_ID('dbo.sp_DeleteProduct', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_DeleteProduct;

IF OBJECT_ID('dbo.sp_CreateInvoiceHeader', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CreateInvoiceHeader;
IF OBJECT_ID('dbo.sp_AddInvoiceItem', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AddInvoiceItem;
IF OBJECT_ID('dbo.sp_GetInvoices', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetInvoices;
IF OBJECT_ID('dbo.sp_GetInvoiceById', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetInvoiceById;
IF OBJECT_ID('dbo.sp_UpdateInvoicePaymentStatus', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_UpdateInvoicePaymentStatus;

IF OBJECT_ID('dbo.sp_GetDashboardSummary', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetDashboardSummary;
IF OBJECT_ID('dbo.sp_GetSalesReport', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetSalesReport;
GO

-- ====================================================================
-- CUSTOMER STORED PROCEDURES
-- ====================================================================

-- 1. Get All Customers (with optional search filter)
CREATE PROCEDURE dbo.sp_GetCustomers
    @Search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        CustomerId, CustomerName, Phone, Email, Address, GSTIN, CreatedAt
    FROM dbo.Customers
    WHERE (@Search IS NULL OR 
           CustomerName LIKE '%' + @Search + '%' OR 
           Phone LIKE '%' + @Search + '%' OR 
           Email LIKE '%' + @Search + '%' OR
           GSTIN LIKE '%' + @Search + '%')
    ORDER BY CustomerId DESC;
END;
GO

-- 2. Get Customer By ID
CREATE PROCEDURE dbo.sp_GetCustomerById
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        CustomerId, CustomerName, Phone, Email, Address, GSTIN, CreatedAt
    FROM dbo.Customers
    WHERE CustomerId = @CustomerId;
END;
GO

-- 3. Add Customer
CREATE PROCEDURE dbo.sp_AddCustomer
    @CustomerName NVARCHAR(100),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100) = NULL,
    @Address NVARCHAR(255) = NULL,
    @GSTIN NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address, GSTIN, CreatedAt)
    VALUES (@CustomerName, @Phone, @Email, @Address, @GSTIN, GETDATE());

    SELECT SCOPE_IDENTITY() AS NewCustomerId;
END;
GO

-- 4. Update Customer
CREATE PROCEDURE dbo.sp_UpdateCustomer
    @CustomerId INT,
    @CustomerName NVARCHAR(100),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100) = NULL,
    @Address NVARCHAR(255) = NULL,
    @GSTIN NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Customers
    SET CustomerName = @CustomerName,
        Phone = @Phone,
        Email = @Email,
        Address = @Address,
        GSTIN = @GSTIN
    WHERE CustomerId = @CustomerId;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- 5. Delete Customer
CREATE PROCEDURE dbo.sp_DeleteCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    -- Check if customer has associated invoices
    IF EXISTS (SELECT 1 FROM dbo.Invoices WHERE CustomerId = @CustomerId)
    BEGIN
        RAISERROR('Cannot delete customer because they have associated invoices.', 16, 1);
        RETURN;
    END

    DELETE FROM dbo.Customers WHERE CustomerId = @CustomerId;
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- ====================================================================
-- PRODUCT STORED PROCEDURES
-- ====================================================================

-- 6. Get All Products (with optional search & GST percentage filter)
CREATE PROCEDURE dbo.sp_GetProducts
    @Search NVARCHAR(100) = NULL,
    @GSTFilter DECIMAL(5,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        ProductId, ProductName, Description, HSNCode, Price, GSTPercentage, StockQuantity, CreatedAt
    FROM dbo.Products
    WHERE (@Search IS NULL OR ProductName LIKE '%' + @Search + '%' OR HSNCode LIKE '%' + @Search + '%')
      AND (@GSTFilter IS NULL OR GSTPercentage = @GSTFilter)
    ORDER BY ProductId DESC;
END;
GO

-- 7. Get Product By ID
CREATE PROCEDURE dbo.sp_GetProductById
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        ProductId, ProductName, Description, HSNCode, Price, GSTPercentage, StockQuantity, CreatedAt
    FROM dbo.Products
    WHERE ProductId = @ProductId;
END;
GO

-- 8. Add Product
CREATE PROCEDURE dbo.sp_AddProduct
    @ProductName NVARCHAR(100),
    @Description NVARCHAR(255) = NULL,
    @HSNCode NVARCHAR(20),
    @Price DECIMAL(18,2),
    @GSTPercentage DECIMAL(5,2),
    @StockQuantity INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Products (ProductName, Description, HSNCode, Price, GSTPercentage, StockQuantity, CreatedAt)
    VALUES (@ProductName, @Description, @HSNCode, @Price, @GSTPercentage, @StockQuantity, GETDATE());

    SELECT SCOPE_IDENTITY() AS NewProductId;
END;
GO

-- 9. Update Product
CREATE PROCEDURE dbo.sp_UpdateProduct
    @ProductId INT,
    @ProductName NVARCHAR(100),
    @Description NVARCHAR(255) = NULL,
    @HSNCode NVARCHAR(20),
    @Price DECIMAL(18,2),
    @GSTPercentage DECIMAL(5,2),
    @StockQuantity INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Products
    SET ProductName = @ProductName,
        Description = @Description,
        HSNCode = @HSNCode,
        Price = @Price,
        GSTPercentage = @GSTPercentage,
        StockQuantity = @StockQuantity
    WHERE ProductId = @ProductId;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- 10. Delete Product
CREATE PROCEDURE dbo.sp_DeleteProduct
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.InvoiceItems WHERE ProductId = @ProductId)
    BEGIN
        RAISERROR('Cannot delete product because it exists in previous invoices.', 16, 1);
        RETURN;
    END

    DELETE FROM dbo.Products WHERE ProductId = @ProductId;
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- ====================================================================
-- INVOICE STORED PROCEDURES
-- ====================================================================

-- 11. Create Invoice Header
CREATE PROCEDURE dbo.sp_CreateInvoiceHeader
    @InvoiceNumber NVARCHAR(50),
    @CustomerId INT,
    @InvoiceDate DATETIME,
    @SubTotal DECIMAL(18,2),
    @GSTAmount DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @GrandTotal DECIMAL(18,2),
    @PaymentStatus NVARCHAR(20) = 'Unpaid'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Invoices (InvoiceNumber, CustomerId, InvoiceDate, SubTotal, GSTAmount, Discount, GrandTotal, PaymentStatus, CreatedAt)
    VALUES (@InvoiceNumber, @CustomerId, @InvoiceDate, @SubTotal, @GSTAmount, @Discount, @GrandTotal, @PaymentStatus, GETDATE());

    SELECT SCOPE_IDENTITY() AS NewInvoiceId;
END;
GO

-- 12. Add Invoice Item & Update Stock Quantity
CREATE PROCEDURE dbo.sp_AddInvoiceItem
    @InvoiceId INT,
    @ProductId INT,
    @Quantity INT,
    @UnitPrice DECIMAL(18,2),
    @GSTPercentage DECIMAL(5,2),
    @TotalAmount DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    -- Insert line item
    INSERT INTO dbo.InvoiceItems (InvoiceId, ProductId, Quantity, UnitPrice, GSTPercentage, TotalAmount)
    VALUES (@InvoiceId, @ProductId, @Quantity, @UnitPrice, @GSTPercentage, @TotalAmount);

    -- Reduce stock quantity for the product
    UPDATE dbo.Products
    SET StockQuantity = StockQuantity - @Quantity
    WHERE ProductId = @ProductId;
END;
GO

-- 13. Get Invoices List (with INNER JOIN to Customer Name, filter by search, status, and date range)
CREATE PROCEDURE dbo.sp_GetInvoices
    @Search NVARCHAR(100) = NULL,
    @Status NVARCHAR(20) = NULL,
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        i.InvoiceId,
        i.InvoiceNumber,
        i.CustomerId,
        c.CustomerName,
        c.Phone AS CustomerPhone,
        c.GSTIN AS CustomerGSTIN,
        i.InvoiceDate,
        i.SubTotal,
        i.GSTAmount,
        i.Discount,
        i.GrandTotal,
        i.PaymentStatus,
        i.CreatedAt
    FROM dbo.Invoices i
    INNER JOIN dbo.Customers c ON i.CustomerId = c.CustomerId
    WHERE (@Search IS NULL OR i.InvoiceNumber LIKE '%' + @Search + '%' OR c.CustomerName LIKE '%' + @Search + '%')
      AND (@Status IS NULL OR @Status = 'All' OR i.PaymentStatus = @Status)
      AND (@FromDate IS NULL OR i.InvoiceDate >= @FromDate)
      AND (@ToDate IS NULL OR i.InvoiceDate <= @ToDate)
    ORDER BY i.InvoiceId DESC;
END;
GO

-- 14. Get Single Invoice By ID (Returns 2 Result Sets: Header + Items with Product Join)
CREATE PROCEDURE dbo.sp_GetInvoiceById
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Result Set 1: Invoice Header + Customer Details
    SELECT 
        i.InvoiceId,
        i.InvoiceNumber,
        i.CustomerId,
        c.CustomerName,
        c.Phone AS CustomerPhone,
        c.Email AS CustomerEmail,
        c.Address AS CustomerAddress,
        c.GSTIN AS CustomerGSTIN,
        i.InvoiceDate,
        i.SubTotal,
        i.GSTAmount,
        i.Discount,
        i.GrandTotal,
        i.PaymentStatus,
        i.CreatedAt
    FROM dbo.Invoices i
    INNER JOIN dbo.Customers c ON i.CustomerId = c.CustomerId
    WHERE i.InvoiceId = @InvoiceId;

    -- Result Set 2: Invoice Line Items + Product Details
    SELECT 
        ii.InvoiceItemId,
        ii.InvoiceId,
        ii.ProductId,
        p.ProductName,
        p.HSNCode,
        ii.Quantity,
        ii.UnitPrice,
        ii.GSTPercentage,
        ii.TotalAmount
    FROM dbo.InvoiceItems ii
    INNER JOIN dbo.Products p ON ii.ProductId = p.ProductId
    WHERE ii.InvoiceId = @InvoiceId;
END;
GO

-- 15. Update Payment Status
CREATE PROCEDURE dbo.sp_UpdateInvoicePaymentStatus
    @InvoiceId INT,
    @PaymentStatus NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Invoices
    SET PaymentStatus = @PaymentStatus
    WHERE InvoiceId = @InvoiceId;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- ====================================================================
-- DASHBOARD & REPORTING STORED PROCEDURES
-- ====================================================================

-- 16. Dashboard Summary
CREATE PROCEDURE dbo.sp_GetDashboardSummary
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        (SELECT COUNT(*) FROM dbo.Customers) AS TotalCustomers,
        (SELECT COUNT(*) FROM dbo.Products) AS TotalProducts,
        (SELECT COUNT(*) FROM dbo.Invoices) AS TotalInvoices,
        ISNULL((SELECT SUM(GrandTotal) FROM dbo.Invoices), 0) AS TotalSales,
        ISNULL((SELECT SUM(GSTAmount) FROM dbo.Invoices), 0) AS TotalGSTCollected;
END;
GO

-- 17. Sales Report (Aggregations + Top Products)
CREATE PROCEDURE dbo.sp_GetSalesReport
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Summary Metrics
    SELECT 
        COUNT(InvoiceId) AS TotalInvoicesCount,
        ISNULL(SUM(SubTotal), 0) AS TotalSubTotal,
        ISNULL(SUM(GSTAmount), 0) AS TotalGSTAmount,
        ISNULL(SUM(Discount), 0) AS TotalDiscountAmount,
        ISNULL(SUM(GrandTotal), 0) AS TotalRevenue
    FROM dbo.Invoices
    WHERE (@FromDate IS NULL OR InvoiceDate >= @FromDate)
      AND (@ToDate IS NULL OR InvoiceDate <= @ToDate);

    -- Top 5 Selling Products by Volume
    SELECT TOP 5
        p.ProductId,
        p.ProductName,
        p.HSNCode,
        SUM(ii.Quantity) AS TotalQuantitySold,
        SUM(ii.TotalAmount) AS TotalRevenueGenerated
    FROM dbo.InvoiceItems ii
    INNER JOIN dbo.Products p ON ii.ProductId = p.ProductId
    INNER JOIN dbo.Invoices i ON ii.InvoiceId = i.InvoiceId
    WHERE (@FromDate IS NULL OR i.InvoiceDate >= @FromDate)
      AND (@ToDate IS NULL OR i.InvoiceDate <= @ToDate)
    GROUP BY p.ProductId, p.ProductName, p.HSNCode
    ORDER BY TotalQuantitySold DESC;
END;
GO
