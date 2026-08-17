namespace TaxEase.Models
{
    public class DashboardSummary
    {
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalGSTCollected { get; set; }
        public List<Invoice> RecentInvoices { get; set; } = new List<Invoice>();
    }
}
