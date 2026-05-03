using System.Windows;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.Views;

namespace ArtGalleryManagement
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Initialize navigation service
            NavigationService.Initialize(MainFrame);
            
            // Start with Login page (not Home)
            NavigationService.NavigateTo(new LoginView());
        }
    }
}
