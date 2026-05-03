using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Views
{
    public partial class AddArtworkWindow : Window
    {
        private readonly ArtworkRepository _artworkRepository;
        private readonly Artwork? _editingArtwork;
        private List<ArtistItem> _artists = new();
        public bool IsSaved { get; private set; }

        // Helper class for artist dropdown
        public class ArtistItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        // Constructor for adding new artwork
        public AddArtworkWindow()
        {
            InitializeComponent();
            _artworkRepository = new ArtworkRepository();
            _editingArtwork = null;
            LoadArtists();
        }

        // Constructor for editing existing artwork
        public AddArtworkWindow(Artwork artwork) : this()
        {
            _editingArtwork = artwork;
            WindowTitle.Text = "EDIT ARTWORK";
            
            // Show status field for editing
            StatusLabel.Visibility = Visibility.Visible;
            StatusComboBox.Visibility = Visibility.Visible;
            
            // Hide inventory code (can't change)
            CodeTextBox.IsEnabled = false;
            
            LoadArtworkData();
        }

        private void LoadArtists()
        {
            try
            {
                var artistTuples = _artworkRepository.GetArtistsForDropdown();
                _artists = new List<ArtistItem>();
                
                foreach (var (id, name) in artistTuples)
                {
                    _artists.Add(new ArtistItem { Id = id, Name = name });
                }
                
                ArtistComboBox.ItemsSource = _artists;
                
                if (_artists.Count > 0)
                    ArtistComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading artists: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadArtworkData()
        {
            if (_editingArtwork == null) return;

            TitleTextBox.Text = _editingArtwork.Title;
            CodeTextBox.Text = _editingArtwork.Code;
            PriceTextBox.Text = _editingArtwork.Price?.ToString() ?? "";
            MediumTextBox.Text = _editingArtwork.Medium ?? "";
            DimensionsTextBox.Text = _editingArtwork.Size ?? "";
            YearTextBox.Text = _editingArtwork.YearCreated?.ToString() ?? "";
            DescriptionTextBox.Text = _editingArtwork.Description ?? "";

            // Set status
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content?.ToString() == _editingArtwork.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }

            // Try to select the correct artist (by name match)
            if (!string.IsNullOrEmpty(_editingArtwork.Artist))
            {
                for (int i = 0; i < _artists.Count; i++)
                {
                    if (_artists[i].Name == _editingArtwork.Artist)
                    {
                        ArtistComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Artwork title is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CodeTextBox.Text) && _editingArtwork == null)
            {
                MessageBox.Show("Inventory code is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ArtistComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an artist.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var artwork = _editingArtwork ?? new Artwork();
                artwork.Title = TitleTextBox.Text.Trim();
                artwork.Code = CodeTextBox.Text.Trim();
                artwork.Medium = string.IsNullOrWhiteSpace(MediumTextBox.Text) ? null : MediumTextBox.Text.Trim();
                artwork.Size = string.IsNullOrWhiteSpace(DimensionsTextBox.Text) ? null : DimensionsTextBox.Text.Trim();
                artwork.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim();

                // Parse price
                if (!string.IsNullOrWhiteSpace(PriceTextBox.Text))
                {
                    if (decimal.TryParse(PriceTextBox.Text, out decimal price))
                    {
                        artwork.Price = price;
                    }
                    else
                    {
                        MessageBox.Show("Invalid price format.", "Validation Error", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    artwork.Price = 0;
                }

                // Parse year
                if (!string.IsNullOrWhiteSpace(YearTextBox.Text))
                {
                    if (int.TryParse(YearTextBox.Text, out int year))
                    {
                        artwork.YearCreated = year;
                    }
                    else
                    {
                        MessageBox.Show("Invalid year format.", "Validation Error", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Get selected artist
                var selectedArtist = ArtistComboBox.SelectedItem as ArtistItem;
                int artistId = selectedArtist?.Id ?? 0;

                // Save to database
                if (_editingArtwork == null)
                {
                    _artworkRepository.AddArtwork(artwork, artistId);
                    MessageBox.Show("Artwork added successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Get status for update
                    var selectedStatus = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Available";
                    artwork.Status = selectedStatus;
                    
                    _artworkRepository.UpdateArtwork(artwork);
                    MessageBox.Show("Artwork updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                IsSaved = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving artwork: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
