using System.Data;
using Microsoft.Data.SqlClient;

using TaxEase.Data;
using TaxEase.Models;

namespace TaxEase.Services
{
    public class InvoiceService
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly ProductService _productService;
        private readonly CustomerService _customerService;

        public InvoiceService(DatabaseHelper dbHelper, ProductService productService, CustomerService customerService)
        {
            _dbHelper = dbHelper;
            _productService = productService;
            _customerService = customerService;
        }

        public List<Invoice> GetInvoices(string? search = null, string? status = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var invoices = new List<Invoice>();
            using var connection = _dbHelper.GetConnection();

            var parameters = new[]
            {
                new SqlParameter("@Search", (object?)search ?? DBNull.Value),
                new SqlParameter("@Status", (object?)status ?? DBNull.Value),
                new SqlParameter("@FromDate", (object?)fromDate ?? DBNull.Value),
                new SqlParameter("@ToDate", (object?)toDate ?? DBNull.Value)
            };

            using var reader = _dbHelper.ExecuteReader(connection, "sp_GetInvoices", parameters);
            while (reader.Read())
            {
                invoices.Add(new Invoice
                {
                    InvoiceId = Convert.ToInt32(reader["InvoiceId"]),
                    InvoiceNumber = reader["InvoiceNumber"].ToString() ?? string.Empty,
                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                    CustomerName = reader["CustomerName"].ToString() ?? string.Empty,
                    CustomerPhone = reader["CustomerPhone"] != DBNull.Value ? reader["CustomerPhone"].ToString()! : string.Empty,
                    CustomerGSTIN = reader["CustomerGSTIN"] != DBNull.Value ? reader["CustomerGSTIN"].ToString() : null,
                    InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]),
                    SubTotal = Convert.ToDecimal(reader["SubTotal"]),
                    GSTAmount = Convert.ToDecimal(reader["GSTAmount"]),
                    Discount = Convert.ToDecimal(reader["Discount"]),
                    GrandTotal = Convert.ToDecimal(reader["GrandTotal"]),
                    PaymentStatus = reader["PaymentStatus"].ToString() ?? "Unpaid",
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return invoices;
        }

        public Invoice? GetInvoiceById(int invoiceId)
        {
            using var connection = _dbHelper.GetConnection();
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", invoiceId) // Using SP sp_GetInvoiceById
            };

            var cmd = new SqlCommand("sp_GetInvoiceById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);

            using var reader = cmd.ExecuteReader();

            // Result Set 1: Header
            Invoice? invoice = null;
            if (reader.Read())
            {
                invoice = new Invoice
                {
                    InvoiceId = Convert.ToInt32(reader["InvoiceId"]),
                    InvoiceNumber = reader["InvoiceNumber"].ToString() ?? string.Empty,
                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                    CustomerName = reader["CustomerName"].ToString() ?? string.Empty,
                    CustomerPhone = reader["CustomerPhone"] != DBNull.Value ? reader["CustomerPhone"].ToString()! : string.Empty,
                    CustomerEmail = reader["CustomerEmail"] != DBNull.Value ? reader["CustomerEmail"].ToString() : null,
                    CustomerAddress = reader["CustomerAddress"] != DBNull.Value ? reader["CustomerAddress"].ToString() : null,
                    CustomerGSTIN = reader["CustomerGSTIN"] != DBNull.Value ? reader["CustomerGSTIN"].ToString() : null,
                    InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]),
                    SubTotal = Convert.ToDecimal(reader["SubTotal"]),
                    GSTAmount = Convert.ToDecimal(reader["GSTAmount"]),
                    Discount = Convert.ToDecimal(reader["Discount"]),
                    GrandTotal = Convert.ToDecimal(reader["GrandTotal"]),
                    PaymentStatus = reader["PaymentStatus"].ToString() ?? "Unpaid",
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }

            if (invoice == null) return null;

            // Result Set 2: Items
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    invoice.Items.Add(new InvoiceItem
                    {
                        InvoiceItemId = Convert.ToInt32(reader["InvoiceItemId"]),
                        InvoiceId = Convert.ToInt32(reader["InvoiceId"]),
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        HSNCode = reader["HSNCode"].ToString() ?? string.Empty,
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                        GSTPercentage = Convert.ToDecimal(reader["GSTPercentage"]),
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
                    });
                }
            }

            return invoice;
        }

        /// <summary>
        /// Creates an Invoice and its Items within an explicit SQL Transaction.
        /// Performs dynamic GST math programmatically:
        /// Item Total = Quantity * UnitPrice
        /// Item GST = Item Total * GSTPercentage / 100
        /// SubTotal = Sum(Item Totals)
        /// Total GST = Sum(Item GSTs)
        /// Grand Total = SubTotal + Total GST - Discount
        /// </summary>
        public int CreateInvoice(CreateInvoiceDto dto)
        {
            // 1. Validate Customer
            var customer = _customerService.GetCustomerById(dto.CustomerId);
            if (customer == null)
            {
                throw new ArgumentException($"Customer with ID {dto.CustomerId} does not exist.");
            }

            if (dto.Items == null || dto.Items.Count == 0)
            {
                throw new ArgumentException("An invoice must contain at least one item.");
            }

            // 2. Fetch products and perform calculations programmatically
            decimal calculatedSubTotal = 0;
            decimal calculatedTotalGST = 0;

            var processedItems = new List<InvoiceItem>();

            foreach (var itemDto in dto.Items)
            {
                var product = _productService.GetProductById(itemDto.ProductId);
                if (product == null)
                {
                    throw new ArgumentException($"Product with ID {itemDto.ProductId} does not exist.");
                }

                if (product.StockQuantity < itemDto.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product '{product.ProductName}'. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}");
                }

                decimal itemTotalBase = itemDto.Quantity * product.Price;
                decimal itemGST = itemTotalBase * (product.GSTPercentage / 100m);
                decimal itemTotalWithGST = itemTotalBase + itemGST;

                calculatedSubTotal += itemTotalBase;
                calculatedTotalGST += itemGST;

                processedItems.Add(new InvoiceItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    HSNCode = product.HSNCode,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price,
                    GSTPercentage = product.GSTPercentage,
                    TotalAmount = itemTotalWithGST
                });
            }

            decimal grandTotal = calculatedSubTotal + calculatedTotalGST - dto.Discount;
            if (grandTotal < 0) grandTotal = 0;

            // Generate unique invoice number: INV-YYYYMMDD-XXXX
            string invoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

            // 3. Perform Transactional Database Operations
            using var connection = _dbHelper.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Step A: Insert Invoice Header
                var headerParameters = new[]
                {
                    new SqlParameter("@InvoiceNumber", invoiceNumber),
                    new SqlParameter("@CustomerId", dto.CustomerId),
                    new SqlParameter("@InvoiceDate", dto.InvoiceDate),
                    new SqlParameter("@SubTotal", calculatedSubTotal),
                    new SqlParameter("@GSTAmount", calculatedTotalGST),
                    new SqlParameter("@Discount", dto.Discount),
                    new SqlParameter("@GrandTotal", grandTotal),
                    new SqlParameter("@PaymentStatus", "Unpaid")
                };

                var newInvoiceIdObj = _dbHelper.ExecuteScalarTransactional(connection, transaction, "sp_CreateInvoiceHeader", headerParameters);
                int newInvoiceId = Convert.ToInt32(newInvoiceIdObj);

                // Step B: Insert Line Items & Deduct Stock
                foreach (var lineItem in processedItems)
                {
                    var itemParameters = new[]
                    {
                        new SqlParameter("@InvoiceId", newInvoiceId),
                        new SqlParameter("@ProductId", lineItem.ProductId),
                        new SqlParameter("@Quantity", lineItem.Quantity),
                        new SqlParameter("@UnitPrice", lineItem.UnitPrice),
                        new SqlParameter("@GSTPercentage", lineItem.GSTPercentage),
                        new SqlParameter("@TotalAmount", lineItem.TotalAmount)
                    };

                    _dbHelper.ExecuteNonQueryTransactional(connection, transaction, "sp_AddInvoiceItem", itemParameters);
                }

                // Step C: Commit Transaction atomically
                transaction.Commit();
                return newInvoiceId;
            }
            catch
            {
                // Rollback transaction on failure
                transaction.Rollback();
                throw;
            }
        }

        public bool UpdatePaymentStatus(int invoiceId, string status)
        {
            var validStatuses = new[] { "Paid", "Unpaid", "Pending" };
            if (!validStatuses.Contains(status))
            {
                throw new ArgumentException("Invalid payment status value.");
            }

            var parameters = new[]
            {
                new SqlParameter("@InvoiceId", invoiceId),
                new SqlParameter("@PaymentStatus", status)
            };

            var rowsAffected = _dbHelper.ExecuteNonQuery("sp_UpdateInvoicePaymentStatus", parameters);
            return rowsAffected > 0;
        }
    }
}
