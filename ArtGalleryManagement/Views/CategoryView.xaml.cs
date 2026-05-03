using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.ViewModels;

namespace ArtGalleryManagement.Views
{
    public partial class CategoryView : Page
    {
        public CategoryView()
        {
            InitializeComponent();
            DataContext = new CategoryViewModel();
        }

        private void ArtworkCard_Clicked(object? sender, Artwork artwork)
        {
            // Navigate to artwork detail view
            Services.NavigationService.NavigateTo(new ArtworkDetailView(artwork));
        }
    }
}
