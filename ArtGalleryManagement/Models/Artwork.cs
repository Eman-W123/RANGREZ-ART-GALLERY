namespace ArtGalleryManagement.Models
{
    public class Artwork
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Artist { get; set; }
        public string? ArtistName { get; set; }  // For display (from JOIN)
        public string? Category { get; set; }
        public string? Medium { get; set; }
        public string Size { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string? ImagePath { get; set; }
        public string? Description { get; set; }
        public int? YearCreated { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? Status { get; set; } = "Available";  // Available, Sold, Reserved
    }
}
