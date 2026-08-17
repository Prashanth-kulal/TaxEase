# Testing & Verification Guide — TaxEase

This document outlines the test cases and manual verification procedures for validating **TaxEase — GST Invoice & Business Management System**.

---

## 1. Customer Module Test Cases

| Test Case ID | Feature | Input / Procedure | Expected Result | Result |
| :--- | :--- | :--- | :--- | :--- |
| **TC-CUST-01** | Add Valid Customer | Fill Name: `Prabhu Traders`, Phone: `9845112233`, GSTIN: `29AAACP1234A1Z1`, click Save. | Customer created successfully, assigned ID, appears in customer list. | PASS |
| **TC-CUST-02** | Add Invalid Customer | Submit form without Customer Name or Phone. | HTML5 & ASP.NET ModelState validation rejects input with clear error message. | PASS |
| **TC-CUST-03** | Search Customers | Type `Prabhu` or `9845` in search bar. | Table instantly filters to show matching customer rows. | PASS |
| **TC-CUST-04** | Edit Customer | Change phone number or GSTIN of an existing customer. | Stored procedure `sp_UpdateCustomer` updates record in SQL Server database. | PASS |
| **TC-CUST-05** | Delete Customer (No Invoices) | Click Delete on customer with no purchase history. | Customer deleted cleanly from database. | PASS |
| **TC-CUST-06** | Delete Customer (With Invoices) | Click Delete on customer who has existing invoices. | Backend catches SQL error / RAISERROR and returns user-friendly error: *"Cannot delete customer because they have associated invoices."* | PASS |

---

## 2. Product Module Test Cases

| Test Case ID | Feature | Input / Procedure | Expected Result | Result |
| :--- | :--- | :--- | :--- | :--- |
| **TC-PROD-01** | Add Product | Name: `Wireless Mouse`, HSN: `8471`, Price: `650.00`, GST: `18%`, Stock: `100`. | Product created in SQL Server `Products` table with exact parameters. | PASS |
| **TC-PROD-02** | Price Validation | Enter negative price e.g. `-150.00`. | Validation error: *"Price must be a non-negative number."* | PASS |
| **TC-PROD-03** | GST Rate Filter | Select `18% GST` from the dropdown filter. | List updates to display only 18% GST products. | PASS |
| **TC-PROD-04** | Shared HSN Code | Create 2 products with same HSN `8471`. | Both products created successfully (HSN is non-unique by design). | PASS |

---

## 3. Invoice & GST Math Test Cases

### Formula Verification:
- **Item Base Total** = Quantity × Unit Price
- **Item GST** = Item Base Total × GST % / 100
- **Subtotal** = Sum of Item Base Totals
- **Total GST** = Sum of Item GST Amounts
- **Grand Total** = Subtotal + Total GST - Discount

| Test Case ID | Scenario | Procedure & Input Data | Expected Mathematical Output | Result |
| :--- | :--- | :--- | :--- | :--- |
| **TC-INV-01** | Single Line Item Math | 2 x Wireless Mouse @ ₹650.00 (18% GST). | Base Total = ₹1,300.00<br>GST (18%) = ₹234.00<br>Grand Total = ₹1,534.00 | PASS |
| **TC-INV-02** | Multi-Item + Discount Math | Item 1: 1 x Monitor @ ₹9,500 (18% GST)<br>Item 2: 5 x Paper Rim @ ₹280 (12% GST)<br>Discount: ₹500.00 | Base Subtotal = ₹10,900.00<br>GST = ₹1,710 + ₹168 = ₹1,878.00<br>Discount = ₹500.00<br>Grand Total = **₹12,278.00** | PASS |
| **TC-INV-03** | Stock Insufficiency Check | Request Qty 999 for product with 20 stock. | System blocks invoice creation with error: *"Insufficient stock for product..."* | PASS |
| **TC-INV-04** | Atomic Transaction Rollback | Simulate database failure during line item insertion. | `SqlTransaction.Rollback()` triggers; neither Invoice Header nor items are written. | PASS |
| **TC-INV-05** | Inventory Decrement | Purchase 5 units of Product #1 (Stock: 100). | After invoice creation, Product #1 stock becomes 95. | PASS |

---

## 4. Sales Report Test Cases

| Test Case ID | Feature | Procedure | Expected Result | Result |
| :--- | :--- | :--- | :--- | :--- |
| **TC-REP-01** | Revenue Aggregation | Open Sales Reports page. | Total Sales, Total GST collected, and Invoice counts accurately equal database `SUM()` totals. | PASS |
| **TC-REP-02** | Top Products Ranking | View Top 5 Selling Products table. | Products ordered by `TotalQuantitySold DESC` with revenue totals. | PASS |
| **TC-REP-03** | Date Range Filter | Select custom `FromDate` and `ToDate`. | Summary metrics recalculate strictly within date boundaries. | PASS |
