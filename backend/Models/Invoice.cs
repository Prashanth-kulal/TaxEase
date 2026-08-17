using System.ComponentModel.DataAnnotations;

namespace TaxEase.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string? CustomerGSTIN { get; set; }
        public string? CustomerAddress { get; set; }
        public string? CustomerEmail { get; set; }

        public DateTime InvoiceDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal GrandTotal { get; set; }
        public string PaymentStatus { get; set; } = "Unpaid";
        public DateTime CreatedAt { get; set; }

        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
