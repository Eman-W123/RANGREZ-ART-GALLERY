using System;
using System.Collections.Generic;

namespace ArtGalleryManagement.Models
{
    public class Customer
    {
        // Database fields
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public int TotalPurchases { get; set; }
        public decimal TotalSpent { get; set; }

        // UI compatibility properties (mapped from database fields)
        public int Id { get => CustomerId; set => CustomerId = value; }
        public string Phone { get => PhoneNumber ?? string.Empty; set => PhoneNumber = value; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime RegisteredDate { get; set; }
        public List<Sale> PurchaseHistory { get; set; } = new List<Sale>();
    }
}
