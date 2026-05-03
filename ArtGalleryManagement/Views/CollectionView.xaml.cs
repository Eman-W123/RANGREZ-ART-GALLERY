using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Services;

namespace ArtGalleryManagement.Views
{
    public partial class CollectionView : Page
    {
        private readonly ArtworkRepository _artworkRepository;
        private ObservableCollection<Artwork> _allArtworks = new();
        private string _currentFilter = "All";
        private string _searchText = "";

        public ObservableCollection<Artwork> FilteredArtworks { get; set; } = new();

        // Role-based access properties for binding in DataTemplate
        public bool CanEditArtworks => UserSession.CanPerformAction("collection", "edit");
        public bool CanDeleteArtworks => UserSession.CanPerformAction("collection", "delete");

        public CollectionView()
        {
            try
            {
                InitializeComponent();
                _artworkRepository = new ArtworkRepository();
                DataContext = this;
                LoadArtworksFromDatabase();
                ApplyRoleBasedAccess();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing Collection: {ex.Message}\n\n{ex.StackTrace}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyRoleBasedAccess()
        {
            // Show/hide Add button based on role
            bool canAdd = UserSession.CanPerformAction("collection", "add");
            AddArtworkButton.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadArtworksFromDatabase()
        {
            try
            {
                var artworks = _artworkRepository.GetAllArtworks();
                
                // Clear and repopulate existing collection to maintain binding
                _allArtworks.Clear();
                foreach (var artwork in artworks)
                {
                    _allArtworks.Add(artwork);
                }
                
                TotalCountText.Text = $"{_allArtworks.Count} Artworks";
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading artworks: {ex.Message}", 
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _allArtworks.AsEnumerable();

            // Apply status filter
            if (_currentFilter != "All")
            {
                filtered = filtered.Where(a => a.Status?.Equals(_currentFilter, StringComparison.OrdinalIgnoreCase) == true);
            }

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                filtered = filtered.Where(a =>
                    (a.Title?.Contains(_searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (a.ArtistName?.Contains(_searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (a.Medium?.Contains(_searchText, StringComparison.OrdinalIgnoreCase) == true));
            }

            FilteredArtworks.Clear();
            foreach (var artwork in filtered)
            {
                FilteredArtworks.Add(artwork);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = SearchBox.Text;
            ApplyFilters();
        }

        private void FilterAll_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "All";
            UpdateFilterButtons();
            ApplyFilters();
        }

        private void FilterAvailable_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Available";
            UpdateFilterButtons();
            ApplyFilters();
        }

        private void FilterSold_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Sold";
            UpdateFilterButtons();
            ApplyFilters();
        }

        private void FilterReserved_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Reserved";
            UpdateFilterButtons();
            ApplyFilters();
        }

        private void UpdateFilterButtons()
        {
            // Reset all to secondary style
            AllButton.Style = (Style)FindResource("SecondaryButtonStyle");
            AvailableButton.Style = (Style)FindResource("SecondaryButtonStyle");
            SoldButton.Style = (Style)FindResource("SecondaryButtonStyle");
            ReservedButton.Style = (Style)FindResource("SecondaryButtonStyle");

            // Set active button to primary style
            switch (_currentFilter)
            {
                case "All":
                    AllButton.Style = (Style)FindResource("PrimaryButtonStyle");
                    break;
                case "Available":
                    AvailableButton.Style = (Style)FindResource("PrimaryButtonStyle");
                    break;
                case "Sold":
                    SoldButton.Style = (Style)FindResource("PrimaryButtonStyle");
                    break;
                case "Reserved":
                    ReservedButton.Style = (Style)FindResource("PrimaryButtonStyle");
                    break;
            }
        }

        private void AddArtwork_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddArtworkWindow();
            addWindow.Owner = Window.GetWindow(this);
            addWindow.ShowDialog();
            
            if (addWindow.IsSaved)
            {
                LoadArtworksFromDatabase();
            }
        }

        private void EditArtwork_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var artwork = button?.Tag as Artwork;
            
            if (artwork == null)
            {
                MessageBox.Show("Could not identify artwork to edit.", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editWindow = new AddArtworkWindow(artwork);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();
            
            if (editWindow.IsSaved)
            {
                LoadArtworksFromDatabase();
            }
        }

        private void DeleteArtwork_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var artwork = button?.Tag as Artwork;
            
            if (artwork == null)
            {
                MessageBox.Show("Could not identify artwork to delete.", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{artwork.Title}'?\n\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _artworkRepository.DeleteArtwork(artwork.Id);
                    MessageBox.Show("Artwork deleted successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadArtworksFromDatabase();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting artwork: {ex.Message}", "Database Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
