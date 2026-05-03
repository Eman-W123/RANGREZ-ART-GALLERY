using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ArtGalleryManagement.Services;
using ArtGalleryManagement.Data;

namespace ArtGalleryManagement.Views
{
    public partial class RegisterView : Page
    {
        private readonly UserRepository _userRepository;

        public RegisterView()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Validate fields
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Please enter your full name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter your email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsValidEmail(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Please enter your phone number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PasswordBox.Password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TermsCheckBox.IsChecked != true)
            {
                MessageBox.Show("Please agree to the Terms of Service and Privacy Policy.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Register user in database
                // Use email as username for simplicity
                string username = EmailTextBox.Text.Split('@')[0]; // Extract username from email
                
                bool registrationSuccess = _userRepository.Register(
                    username, 
                    EmailTextBox.Text, 
                    PasswordBox.Password, 
                    FullNameTextBox.Text
                );

                if (registrationSuccess)
                {
                    MessageBox.Show($"Welcome to Rangrez Art Gallery, {FullNameTextBox.Text}!\n\nYour account has been created successfully.", 
                        "Registration Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                    Services.NavigationService.NavigateTo(new LoginView());
                }
                else
                {
                    MessageBox.Show("Registration failed. Username or email already exists.", 
                        "Registration Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration error: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Login_Click(object sender, MouseButtonEventArgs e)
        {
            Services.NavigationService.NavigateTo(new LoginView());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Services.NavigationService.NavigateTo(new HomeView());
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
