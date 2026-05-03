using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.ViewModels;

namespace ArtGalleryManagement.Views
{
    public partial class ArtworkDetailView : Page
    {
        public ArtworkDetailView()
        {
            InitializeComponent();
            
            // Sample artwork for demonstration
            var sampleArtwork = new Artwork
            {
                Id = 1,
                Code = "ART-2024-001",
                Title = "Sunset Dreams",
                Artist = "Emily Richardson",
                Category = "Painting",
                Medium = "Oil on Canvas",
                Size = "24\" x 36\"",
                Price = 2500.00m,
                YearCreated = 2024,
                IsAvailable = true,
                Description = "A breathtaking composition that captures the ethereal beauty of a coastal sunset. Rich layers of oil paint create depth and luminosity, while masterful brushwork conveys both tranquility and movement. This piece invites viewers to lose themselves in the interplay of warm oranges, deep purples, and soft golds that dance across the canvas."
            };

            DataContext = new ArtworkDetailViewModel(sampleArtwork);
        }

        public ArtworkDetailView(Artwork artwork)
        {
            InitializeComponent();
            DataContext = new ArtworkDetailViewModel(artwork);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigate back
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                // Default to home view
                Services.NavigationService.NavigateTo(new HomeView());
            }
        }
    }
}
