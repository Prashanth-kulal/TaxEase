using System.Data;
using Microsoft.Data.SqlClient;

using TaxEase.Data;
using TaxEase.Models;

namespace TaxEase.Services
{
    public class ReportService
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly InvoiceService _invoiceService;

        public ReportService(DatabaseHelper dbHelper, InvoiceService invoiceService)
        {
            _dbHelper = dbHelper;
            _invoiceService = invoiceService;
        }

        public DashboardSummary GetDashboardSummary()
        {
            var summary = new DashboardSummary();
            using var connection = _dbHelper.GetConnection();

            using var reader = _dbHelper.ExecuteReader(connection, "sp_GetDashboardSummary");
            if (reader.Read())
            {
                summary.TotalCustomers = Convert.ToInt32(reader["TotalCustomers"]);
                summary.TotalProducts = Convert.ToInt32(reader["TotalProducts"]);
                summary.TotalInvoices = Convert.ToInt32(reader["TotalInvoices"]);
                summary.TotalSales = Convert.ToDecimal(reader["TotalSales"]);
                summary.TotalGSTCollected = Convert.ToDecimal(reader["TotalGSTCollected"]);
            }

            // Get top 5 recent invoices
            summary.RecentInvoices = _invoiceService.GetInvoices().Take(5).ToList();

            return summary;
        }

        public SalesReport GetSalesReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var report = new SalesReport();
            using var connection = _dbHelper.GetConnection();

            var cmd = new SqlCommand("sp_GetSalesReport", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@FromDate", (object?)fromDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ToDate", (object?)toDate ?? DBNull.Value);

            using var reader = cmd.ExecuteReader();

            // Result Set 1: Summary Aggregation
            if (reader.Read())
            {
                report.TotalInvoicesCount = Convert.ToInt32(reader["TotalInvoicesCount"]);
                report.TotalSubTotal = Convert.ToDecimal(reader["TotalSubTotal"]);
                report.TotalGSTAmount = Convert.ToDecimal(reader["TotalGSTAmount"]);
                report.TotalDiscountAmount = Convert.ToDecimal(reader["TotalDiscountAmount"]);
                report.TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]);
            }

            // Result Set 2: Top Products
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    report.TopProducts.Add(new TopSellingProduct
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        HSNCode = reader["HSNCode"].ToString() ?? string.Empty,
                        TotalQuantitySold = Convert.ToInt32(reader["TotalQuantitySold"]),
                        TotalRevenueGenerated = Convert.ToDecimal(reader["TotalRevenueGenerated"])
                    });
                }
            }

            return report;
        }
    }
}
