using System;
using System.Windows;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Views
{
    public partial class AddArtistWindow : Window
    {
        private readonly ArtistRepository _artistRepository;
        private readonly Artist? _editingArtist;
        public bool IsSaved { get; private set; }

        // Constructor for adding new artist
        public AddArtistWindow()
        {
            InitializeComponent();
            _artistRepository = new ArtistRepository();
            _editingArtist = null;
        }

        // Constructor for editing existing artist
        public AddArtistWindow(Artist artist) : this()
        {
            _editingArtist = artist;
            WindowTitle.Text = "EDIT ARTIST";
            LoadArtistData();
        }

        private void LoadArtistData()
        {
            if (_editingArtist == null) return;

            NameTextBox.Text = _editingArtist.Name;
            CountryTextBox.Text = _editingArtist.Nationality ?? "Pakistan";
            BirthYearTextBox.Text = _editingArtist.BirthDate?.Year.ToString() ?? "";
            EmailTextBox.Text = _editingArtist.ContactEmail ?? "";
            PhoneTextBox.Text = _editingArtist.PhoneNumber ?? "";
            CommissionTextBox.Text = _editingArtist.Commission.ToString();
            BiographyTextBox.Text = _editingArtist.Biography ?? "";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation - Name required
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Artist name is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation - Email format
            if (!string.IsNullOrWhiteSpace(EmailTextBox.Text) && !IsValidEmail(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter a valid email address (must contain @).", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation - Pakistani phone format
            if (!string.IsNullOrWhiteSpace(PhoneTextBox.Text) && !IsValidPakistaniPhone(PhoneTextBox.Text))
            {
                MessageBox.Show("Phone number must start with +92 or 03 (Pakistani format).", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation - Birth year range
            if (!string.IsNullOrWhiteSpace(BirthYearTextBox.Text))
            {
                if (int.TryParse(BirthYearTextBox.Text, out int birthYear))
                {
                    if (birthYear < 1800 || birthYear > DateTime.Now.Year)
                    {
                        MessageBox.Show($"Birth year must be between 1800 and {DateTime.Now.Year}.", "Validation Error", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid birth year format.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // Validation - Commission rate range
            if (!string.IsNullOrWhiteSpace(CommissionTextBox.Text))
            {
                if (decimal.TryParse(CommissionTextBox.Text, out decimal commission))
                {
                    if (commission < 0 || commission > 100)
                    {
                        MessageBox.Show("Commission rate must be between 0 and 100.", "Validation Error", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid commission rate format.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                var artist = _editingArtist ?? new Artist();
                artist.Name = NameTextBox.Text.Trim();
                artist.Nationality = string.IsNullOrWhiteSpace(CountryTextBox.Text) ? "Pakistan" : CountryTextBox.Text.Trim();
                artist.ContactEmail = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
                artist.PhoneNumber = string.IsNullOrWhiteSpace(PhoneTextBox.Text) ? null : PhoneTextBox.Text.Trim();
                artist.Biography = string.IsNullOrWhiteSpace(BiographyTextBox.Text) ? null : BiographyTextBox.Text.Trim();

                // Parse birth year
                if (!string.IsNullOrWhiteSpace(BirthYearTextBox.Text) && int.TryParse(BirthYearTextBox.Text, out int parsedYear))
                {
                    artist.BirthDate = new DateTime(parsedYear, 1, 1);
                }

                // Parse commission
                if (!string.IsNullOrWhiteSpace(CommissionTextBox.Text) && decimal.TryParse(CommissionTextBox.Text, out decimal parsedCommission))
                {
                    artist.Commission = parsedCommission;
                }
                else
                {
                    artist.Commission = 30; // Default
                }

                // Save to database
                if (_editingArtist == null)
                {
                    _artistRepository.AddArtist(artist);
                    MessageBox.Show("Artist added successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _artistRepository.UpdateArtist(artist);
                    MessageBox.Show("Artist updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                IsSaved = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving artist: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");
        }

        private bool IsValidPakistaniPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true;
            phone = phone.Trim();
            return phone.StartsWith("+92") || phone.StartsWith("03");
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
