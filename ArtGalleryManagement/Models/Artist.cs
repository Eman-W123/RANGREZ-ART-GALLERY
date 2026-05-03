using System;

namespace ArtGalleryManagement.Models
{
    public class Artist
    {
        // Database fields
        public int ArtistId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Biography { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Nationality { get; set; }
        public string? ContactEmail { get; set; }
        public string? PhoneNumber { get; set; }
        public string Status { get; set; } = "Active";
        public decimal Commission { get; set; }

        // UI compatibility properties (mapped from database fields)
        public int Id { get => ArtistId; set => ArtistId = value; }
        public string Country { get => Nationality ?? string.Empty; set => Nationality = value; }
        public string Description { get => Biography ?? string.Empty; set => Biography = value; }
        public string? ImageUrl { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public int YearsActive 
        { 
            get => BirthDate.HasValue ? DateTime.Now.Year - BirthDate.Value.Year : 0;
            set { /* Calculated property, ignore setter */ }
        }
        public int ArtworkCount { get; set; }
        public string Email { get => ContactEmail ?? string.Empty; set => ContactEmail = value; }
        public string Phone { get => PhoneNumber ?? string.Empty; set => PhoneNumber = value; }
    }
}
