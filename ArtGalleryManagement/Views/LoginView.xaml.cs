using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.Data;

namespace ArtGalleryManagement.Views
{
    public partial class LoginView : Page
    {
        private readonly UserRepository _userRepository;

        public LoginView()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Please enter your username.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Please enter your password.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Authenticate user with database
                bool isAuthenticated = _userRepository.Login(UsernameTextBox.Text, PasswordBox.Password);

                if (isAuthenticated)
                {
                    // Get user info
                    var userInfo = _userRepository.GetUserInfo(UsernameTextBox.Text);
                    
                    // Set the user session with role-based access
                    UserSession.Login(
                        userInfo.userId,
                        UsernameTextBox.Text,
                        userInfo.fullName,
                        userInfo.role
                    );
                    
                    MessageBox.Show($"Welcome back, {userInfo.fullName}!\nRole: {userInfo.role}", "Login Successful", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    Services.NavigationService.NavigateTo(new HomeView());
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, MouseButtonEventArgs e)
        {
            Services.NavigationService.NavigateTo(new RegisterView());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // Don't allow going back if not logged in
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Please login to continue.", "Login Required", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            Services.NavigationService.NavigateTo(new HomeView());
        }
    }
}
