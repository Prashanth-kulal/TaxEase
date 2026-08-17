# Winman Software India LLP — Interview Preparation Guide

This guide contains technical interview questions, conceptual explanations, and architectural rationale based **strictly on the implemented TaxEase codebase**. Use this document to confidently explain your project during technical interview rounds.

---

## Part 1: Core Technologies & Architectural Choices

### Q1: Why did you choose C# and ASP.NET Core for the backend?
**Answer:**
- **Performance & Reliability**: C# is a strongly-typed, object-oriented language running on the modern .NET cross-platform runtime, offering high throughput and low memory footprint.
- **Industry Alignment**: ASP.NET Core Web API provides built-in Dependency Injection, Middleware pipeline, Model Validation, and clean JSON serialization (`System.Text.Json`).
- **Product Suitability**: Financial and tax software products (like those built by Winman Software) demand precise data typing (`decimal` for monetary values to avoid floating-point rounding errors) and high execution performance.

### Q2: Why did you choose SQL Server and Stored Procedures over an ORM like Entity Framework Core?
**Answer:**
- **Stored Procedures Efficiency**: Stored procedures are pre-compiled and optimized by the SQL Server Query Optimizer, reducing network payload and query parsing overhead.
- **Security against SQL Injection**: Stored procedures use parameters (`SqlParameter`), strictly separating SQL code from user inputs.
- **Enterprise Product Practice**: Commercial tax and accounting software relies on database-centric stored procedures for rapid transactional updates, batch reporting, and strict database security governance.
- **Transparency**: ADO.NET (`Microsoft.Data.SqlClient`) gives complete control over connection management, commands, parameters, and transactions without magic abstractions.

### Q3: Why is `decimal` used for currency and GST values instead of `float` or `double`?
**Answer:**
- `float` and `double` are binary floating-point types representing numbers as powers of 2, which introduces base-10 precision errors (e.g. `0.1 + 0.2 != 0.3`).
- `decimal` is a 128-bit base-10 fixed-point data type specifically designed for financial and monetary calculations where exact decimal precision (e.g. paisa/cents) is mandatory.

---

## Part 2: Database Design & SQL Concepts

### Q4: Explain the relational structure of your database.
**Answer:**
TaxEase consists of 4 normalized tables:
1. `Customers` (1) ───< (N) `Invoices` (One customer can have multiple invoices).
2. `Invoices` (1) ───< (N) `InvoiceItems` (One invoice contains multiple line items).
3. `Products` (1) ───< (N) `InvoiceItems` (One product can be referenced in multiple invoice line items).

### Q5: What is a Primary Key and Foreign Key in your schema?
**Answer:**
- **Primary Key**: A column (or set of columns) that uniquely identifies each row in a table. Example: `CustomerId` in `Customers`, configured as `IDENTITY(1,1)` for auto-incrementing integers.
- **Foreign Key**: A column that enforces a link between data in two tables. Example: `CustomerId` in `Invoices` references `CustomerId` in `Customers`, ensuring an invoice cannot be created for a non-existent customer.

### Q6: Why is `HSNCode` not constrained as `UNIQUE` in the `Products` table?
**Answer:**
In Indian GST regulations, an HSN (Harmonized System of Nomenclature) code categorizes groups of goods (e.g. `8471` covers computer hardware including mice, keyboards, and hard drives). Multiple distinct products share the same HSN code. Constraining HSN as unique would violate real-world business logic.

### Q7: Explain the `INNER JOIN` used in `sp_GetInvoices`.
**Answer:**
```sql
SELECT 
    i.InvoiceId, i.InvoiceNumber, c.CustomerName, i.GrandTotal, i.PaymentStatus
FROM dbo.Invoices i
INNER JOIN dbo.Customers c ON i.CustomerId = c.CustomerId
```
`INNER JOIN` matches rows from `Invoices` and `Customers` where `i.CustomerId = c.CustomerId`. It retrieves customer contact details alongside invoice records in a single query.

---

## Part 3: System Logic & Workflow Execution

### Q8: How does GST calculation work in TaxEase?
**Answer:**
Calculations are executed programmatically in C# (`InvoiceService.cs`):
1. **Item Base Total** = `Quantity × UnitPrice`
2. **Item GST Amount** = `Item Base Total × (GSTPercentage / 100)`
3. **Line Total** = `Item Base Total + Item GST Amount`
4. **SubTotal** = `Sum of all Item Base Totals`
5. **Total GST** = `Sum of all Item GST Amounts`
6. **Grand Total** = `SubTotal + Total GST - Discount`

### Q9: How do you guarantee database consistency when creating an invoice?
**Answer:**
By using explicit **SQL Server Transactions** (`SqlTransaction`) in ADO.NET:
```csharp
using var connection = _dbHelper.GetConnection();
using var transaction = connection.BeginTransaction();
try {
    // Step 1: Execute sp_CreateInvoiceHeader -> Get InvoiceId
    // Step 2: Loop items & Execute sp_AddInvoiceItem -> Insert line item & decrement stock
    transaction.Commit(); // Atomic commit
} catch {
    transaction.Rollback(); // Atomic rollback on failure
    throw;
}
```
If an error occurs while adding the 3rd product of an invoice, `transaction.Rollback()` reverts the header insertion and stock deductions completely.

### Q10: How does the Frontend communicate with the Backend?
**Answer:**
- The frontend is built with pure HTML5, CSS3, Bootstrap 5, and Vanilla JavaScript (`fetch` API).
- JavaScript helper `API.get()`, `API.post()`, `API.put()`, and `API.delete()` send JSON requests to ASP.NET Core Controllers (`/api/customers`, `/api/products`, `/api/invoices`, `/api/reports/sales`).
- ASP.NET Core processes the request, calls the corresponding Service, executes the Stored Procedure via ADO.NET, and returns JSON HTTP responses with standard status codes (`200 OK`, `201 Created`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`).

---

## Part 4: Key Interview QA Cheat-Sheet

| Topic | Key Points to Emphasize |
| :--- | :--- |
| **Architecture** | Simple 3-Tier Layered Architecture: `Frontend → Controllers → Services → ADO.NET → Stored Procedures → SQL Server`. |
| **Security** | Parameterized queries using `SqlParameter` to eliminate SQL Injection risks; input validation via ASP.NET Data Annotations. |
| **Concurrency & Integrity** | `SqlTransaction` for atomic header/line-item insertion; inventory decrement checks before stock deduction. |
| **Reporting** | Efficient SQL aggregation using `COUNT()`, `SUM()`, `GROUP BY`, and `TOP 5` inside stored procedures `sp_GetDashboardSummary` and `sp_GetSalesReport`. |
| **Trade-Offs** | Kept architecture simple without heavy frameworks (React/EF Core) to ensure 100% code clarity and fast execution. |
