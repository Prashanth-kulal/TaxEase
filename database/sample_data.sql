-- ====================================================================
-- TaxEase — GST Invoice & Business Management System
-- Sample Seed Data (Fictional Indian Business Data)
-- ====================================================================

USE TaxEaseDb;
GO

-- Clear existing data in correct FK order
DELETE FROM dbo.InvoiceItems;
DELETE FROM dbo.Invoices;
DELETE FROM dbo.Products;
DELETE FROM dbo.Customers;
GO

-- Re-seed identities
DBCC CHECKIDENT ('dbo.Customers', RESEED, 0);
DBCC CHECKIDENT ('dbo.Products', RESEED, 0);
DBCC CHECKIDENT ('dbo.Invoices', RESEED, 0);
DBCC CHECKIDENT ('dbo.InvoiceItems', RESEED, 0);
GO

-- 1. Insert Sample Customers (Fictional GSTINs)
INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address, GSTIN, CreatedAt) VALUES
('Rajesh Enterprises', '9845012345', 'contact@rajesh-ent.sample', '123 MG Road, Bengaluru, Karnataka - 560001', '29ABCDE1234F1Z5', GETDATE()),
('Apex Tech Solutions', '9811098765', 'billing@apextech.sample', '45 Nehru Place, New Delhi - 110019', '07AAAAA0000A1Z5', GETDATE()),
('South India Retailers', '9444055555', 'accounts@siretail.sample', '78 Anna Salai, Chennai, Tamil Nadu - 600002', '33AAACR1234K1Z2', GETDATE()),
('Verma General Stores', '9723044112', 'verma.stores@sample.in', '12 Station Road, Ahmedabad, Gujarat - 380001', '24BBBBB1111B1Z3', GETDATE()),
('Coastal Traders', '9880077665', 'coastal.traders@sample.in', '89 Bunder Road, Mangaluru, Karnataka - 575001', '29CCCC1234C1Z9', GETDATE());
GO

-- 2. Insert Sample Products (Realistic HSN Codes and GST Percentages)
INSERT INTO dbo.Products (ProductName, Description, HSNCode, Price, GSTPercentage, StockQuantity, CreatedAt) VALUES
('Wireless Optical Mouse', 'Ergonomic 2.4GHz wireless mouse', '8471', 650.00, 18.00, 150, GETDATE()),
('Mechanical Keyboard', 'RGB backlight tactile keyboard', '8471', 2500.00, 18.00, 80, GETDATE()),
('LED Monitor 24-inch', 'Full HD IPS Display 75Hz', '8528', 9500.00, 18.00, 35, GETDATE()),
('A4 Printer Paper Rim (500 Sheets)', '75 GSM Multipurpose Paper', '4802', 280.00, 12.00, 400, GETDATE()),
('Executive Office Chair', 'High-back mesh ergonomic chair', '9403', 680.00, 18.00, 25, GETDATE()),
('USB Flash Drive 64GB', 'USB 3.1 High Speed Pen Drive', '8523', 450.00, 18.00, 200, GETDATE()),
('GST Accounting Software License', 'Single-user annual software subscription', '9983', 4999.00, 18.00, 500, GETDATE()),
('Thermal Billing Paper Roll', '80mm thermal receipt paper roll pack of 10', '4811', 350.00, 5.00, 300, GETDATE());
GO

-- 3. Insert Sample Invoices
INSERT INTO dbo.Invoices (InvoiceNumber, CustomerId, InvoiceDate, SubTotal, GSTAmount, Discount, GrandTotal, PaymentStatus, CreatedAt) VALUES
('INV-2026-001', 1, GETDATE() - 5, 3800.00, 684.00, 100.00, 4384.00, 'Paid', GETDATE() - 5),
('INV-2026-002', 2, GETDATE() - 3, 19000.00, 3420.00, 500.00, 21920.00, 'Paid', GETDATE() - 3),
('INV-2026-003', 3, GETDATE() - 1, 1400.00, 168.00, 0.00, 1568.00, 'Unpaid', GETDATE() - 1);
GO

-- 4. Insert Sample Invoice Items
INSERT INTO dbo.InvoiceItems (InvoiceId, ProductId, Quantity, UnitPrice, GSTPercentage, TotalAmount) VALUES
-- For INV-2026-001
(1, 1, 2, 650.00, 18.00, 1534.00), -- (2 * 650) + 18% = 1300 + 234 = 1534
(1, 2, 1, 2500.00, 18.00, 2950.00), -- (1 * 2500) + 18% = 2500 + 450 = 2950

-- For INV-2026-002
(2, 3, 2, 9500.00, 18.00, 22420.00), -- (2 * 9500) + 18% = 19000 + 3420 = 22420

-- For INV-2026-003
(3, 4, 5, 280.00, 12.00, 1568.00); -- (5 * 280) + 12% = 1400 + 168 = 1568
GO
