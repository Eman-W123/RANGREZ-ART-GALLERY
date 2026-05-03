using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.ViewModels;

namespace ArtGalleryManagement.Views
{
    public partial class HomeView : Page
    {
        public HomeView()
        {
            InitializeComponent();
            DataContext = new HomeViewModel();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Start fade-in animation when page loads
            var storyboard = (Storyboard)Resources["FadeInStoryboard"];
            storyboard.Begin();
        }

        private void ArtworkCard_Clicked(object? sender, Artwork artwork)
        {
            // Navigate to artwork detail view
            Services.NavigationService.NavigateTo(new ArtworkDetailView(artwork));
        }

        private void ViewAllButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to collection view
            Services.NavigationService.NavigateTo(new CollectionView());
        }
    }
}
