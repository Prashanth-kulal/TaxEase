namespace TaxEase.Models
{
    public class TopSellingProduct
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenueGenerated { get; set; }
    }

    public class SalesReport
    {
        public int TotalInvoicesCount { get; set; }
        public decimal TotalSubTotal { get; set; }
        public decimal TotalGSTAmount { get; set; }
        public decimal TotalDiscountAmount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<TopSellingProduct> TopProducts { get; set; } = new List<TopSellingProduct>();
    }
}
