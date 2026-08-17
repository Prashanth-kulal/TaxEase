using System.ComponentModel.DataAnnotations;

namespace TaxEase.Models
{
    public class InvoiceItem
    {
        public int InvoiceItemId { get; set; }
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Range(0, 9999999.99, ErrorMessage = "Unit price must be non-negative.")]
        public decimal UnitPrice { get; set; }

        public decimal GSTPercentage { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
