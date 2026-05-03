using System;

namespace ArtGalleryManagement.Models
{
    public class Exhibition
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ExhibitionType { get; set; }  // Solo, Group, Themed, Permanent
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Location { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Curator { get; set; }
        public string? Status { get; set; }  // Planned, Ongoing, Completed, Cancelled
        
        // Artwork count from junction table
        public int ArtworkCount { get; set; }
        
        // For backward compatibility
        public string? CoverImagePath { get; set; }
        public string? Venue { get; set; }
        public bool IsActive => Status == "Ongoing";
        
        public string DateRange => $"{StartDate:MMM dd} - {EndDate:MMM dd, yyyy}";
        public string DisplayStatus => Status ?? "Unknown";
        public string ArtworkCountDisplay => $"{ArtworkCount} Artwork{(ArtworkCount != 1 ? "s" : "")}";
    }
}
