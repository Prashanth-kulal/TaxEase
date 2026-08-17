using System.ComponentModel.DataAnnotations;

namespace TaxEase.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "HSN code is required.")]
        [StringLength(20)]
        public string HSNCode { get; set; } = string.Empty;

        [Range(0.00, 9999999.99, ErrorMessage = "Price must be a non-negative number.")]
        public decimal Price { get; set; }

        [Range(0.00, 100.00, ErrorMessage = "GST percentage must be a valid percentage (0%, 5%, 12%, 18%, 28%).")]
        public decimal GSTPercentage { get; set; }

        [Range(0, 100000, ErrorMessage = "Stock quantity must be non-negative.")]
        public int StockQuantity { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
