using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.Views;

namespace ArtGalleryManagement.Controls
{
    public partial class TopNavBar : UserControl
    {
        public TopNavBar()
        {
            InitializeComponent();
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new HomeView());
        }

        private void BtnArtist_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new ArtistsView());
        }

        private void BtnCollection_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new CollectionView());
        }

        private void BtnExhibition_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new ExhibitionView());
        }

        private void BtnMedia_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Create MediaView
            MessageBox.Show("Media view coming soon!", "Navigation", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Create AboutView
            MessageBox.Show("About view coming soon!", "Navigation", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnContact_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new ContactView());
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Create LoginView
            MessageBox.Show("Login functionality coming soon!", "Authentication", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Create RegisterView
            MessageBox.Show("Register functionality coming soon!", "Authentication", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
