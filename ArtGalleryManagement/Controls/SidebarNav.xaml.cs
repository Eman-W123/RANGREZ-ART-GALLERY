using System;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.Views;

namespace ArtGalleryManagement.Controls
{
    public partial class SidebarNav : UserControl
    {
        public SidebarNav()
        {
            InitializeComponent();
            
            // Subscribe to session changes
            UserSession.SessionChanged += UpdateMenuVisibility;
            
            // Initial update
            Loaded += (s, e) => UpdateMenuVisibility();
        }

        /// <summary>
        /// Updates menu visibility based on user role
        /// </summary>
        private void UpdateMenuVisibility()
        {
            if (!IsLoaded) return;

            bool isLoggedIn = UserSession.IsLoggedIn;
            string role = UserSession.Role;

            // Show/Hide Login, Register, Logout based on login state
            BtnLogin.Visibility = isLoggedIn ? Visibility.Collapsed : Visibility.Visible;
            BtnRegister.Visibility = isLoggedIn ? Visibility.Collapsed : Visibility.Visible;
            BtnLogout.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;

            // Show user info when logged in
            if (isLoggedIn)
            {
                UserInfoText.Text = $"👤 {UserSession.FullName}\n({role})";
                UserInfoText.Visibility = Visibility.Visible;
            }
            else
            {
                UserInfoText.Visibility = Visibility.Collapsed;
            }

            // Home, About, Contact - always visible when logged in
            BtnHome.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            BtnAbout.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            BtnContact.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;

            // Role-based menu visibility
            if (isLoggedIn)
            {
                switch (role)
                {
                    case "Admin":
                    case "Manager":
                        // Full access to everything
                        BtnArtists.Visibility = Visibility.Visible;
                        BtnCollection.Visibility = Visibility.Visible;
                        BtnExhibition.Visibility = Visibility.Visible;
                        BtnSales.Visibility = Visibility.Visible;
                        BtnCustomers.Visibility = Visibility.Visible;
                        BtnReports.Visibility = Visibility.Visible;
                        break;

                    case "Curator":
                        // Artists, Collection, Exhibition only
                        BtnArtists.Visibility = Visibility.Visible;
                        BtnCollection.Visibility = Visibility.Visible;
                        BtnExhibition.Visibility = Visibility.Visible;
                        BtnSales.Visibility = Visibility.Collapsed;
                        BtnCustomers.Visibility = Visibility.Collapsed;
                        BtnReports.Visibility = Visibility.Collapsed;
                        break;

                    case "Sales Staff":
                        // Sales and Customers only
                        BtnArtists.Visibility = Visibility.Collapsed;
                        BtnCollection.Visibility = Visibility.Collapsed;
                        BtnExhibition.Visibility = Visibility.Collapsed;
                        BtnSales.Visibility = Visibility.Visible;
                        BtnCustomers.Visibility = Visibility.Visible;
                        BtnReports.Visibility = Visibility.Collapsed;
                        break;

                    case "Viewer":
                        // View all except Reports
                        BtnArtists.Visibility = Visibility.Visible;
                        BtnCollection.Visibility = Visibility.Visible;
                        BtnExhibition.Visibility = Visibility.Visible;
                        BtnSales.Visibility = Visibility.Visible;
                        BtnCustomers.Visibility = Visibility.Visible;
                        BtnReports.Visibility = Visibility.Collapsed;
                        break;

                    default:
                        // Hide all management menus for unknown roles
                        BtnArtists.Visibility = Visibility.Collapsed;
                        BtnCollection.Visibility = Visibility.Collapsed;
                        BtnExhibition.Visibility = Visibility.Collapsed;
                        BtnSales.Visibility = Visibility.Collapsed;
                        BtnCustomers.Visibility = Visibility.Collapsed;
                        BtnReports.Visibility = Visibility.Collapsed;
                        break;
                }
            }
            else
            {
                // Not logged in - hide all main navigation
                BtnArtists.Visibility = Visibility.Collapsed;
                BtnCollection.Visibility = Visibility.Collapsed;
                BtnExhibition.Visibility = Visibility.Collapsed;
                BtnSales.Visibility = Visibility.Collapsed;
                BtnCustomers.Visibility = Visibility.Collapsed;
                BtnReports.Visibility = Visibility.Collapsed;
            }
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                NavigationService.NavigateTo(new LoginView());
                return;
            }
            NavigationService.NavigateTo(new HomeView());
        }

        private void Artists_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.HasAccessTo("artists"))
            {
                MessageBox.Show("You don't have access to this feature.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.NavigateTo(new ArtistsView());
        }

        private void Collection_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.HasAccessTo("collection"))
            {
                MessageBox.Show("You don't have access to this feature.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                NavigationService.NavigateTo(new CollectionView());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Collection: {ex.Message}", "Error");
            }
        }

        private void Exhibition_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.HasAccessTo("exhibition"))
            {
                MessageBox.Show("You don't have access to this feature.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.NavigateTo(new ExhibitionView());
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new AboutView());
        }

        private void Contact_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new ContactView());
        }

        private void Sales_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.HasAccessTo("sales"))
            {
                MessageBox.Show("You don't have access to this feature.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.NavigateTo(new SalesView());
        }

        private void Customers_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.HasAccessTo("customers"))
            {
                MessageBox.Show("You don't have access to this feature.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.NavigateTo(new CustomersView());
        }

        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.HasAccessTo("reports"))
            {
                MessageBox.Show("You don't have access to this feature.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.NavigateTo(new ReportsView());
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new LoginView());
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.NavigateTo(new RegisterView());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                UserSession.Logout();
                NavigationService.NavigateTo(new LoginView());
            }
        }
    }
}
