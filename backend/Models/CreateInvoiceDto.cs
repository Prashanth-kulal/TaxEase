using System.ComponentModel.DataAnnotations;

namespace TaxEase.Models
{
    public class CreateInvoiceItemDto
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public int ProductId { get; set; }

        [Range(1, 10000, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }

    public class CreateInvoiceDto
    {
        [Required(ErrorMessage = "Customer selection is required.")]
        public int CustomerId { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Range(0, 999999, ErrorMessage = "Discount cannot be negative.")]
        public decimal Discount { get; set; } = 0;

        [Required(ErrorMessage = "At least one item is required in the invoice.")]
        [MinLength(1, ErrorMessage = "Invoice must contain at least one item.")]
        public List<CreateInvoiceItemDto> Items { get; set; } = new List<CreateInvoiceItemDto>();
    }
}
