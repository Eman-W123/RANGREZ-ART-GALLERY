using System;

namespace ArtGalleryManagement.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public string ArtworkTitle { get; set; } = string.Empty;
        public string ArtworkCode { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty; // Paid, Pending, Refunded
        public DateTime SaleDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
