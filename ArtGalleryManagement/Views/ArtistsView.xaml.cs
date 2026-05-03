using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Services;
using System.Linq;

namespace ArtGalleryManagement.Views
{
    public partial class ArtistsView : Page
    {
        private readonly ArtistRepository _artistRepository;
        private Artist? _selectedArtist;
        public ObservableCollection<Artist> AllArtists { get; set; } = new();
        public ObservableCollection<Artist> FilteredArtists { get; set; } = new();

        public ArtistsView()
        {
            InitializeComponent();
            _artistRepository = new ArtistRepository();
            LoadArtistsFromDatabase();
            DataContext = this;
            
            // Apply role-based button visibility
            ApplyRoleBasedAccess();
        }

        private void ApplyRoleBasedAccess()
        {
            // Show/hide Add button based on role
            bool canAdd = UserSession.CanPerformAction("artists", "add");
            AddArtistButton.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
            
            // Show/hide Edit/Delete buttons based on role
            bool canEdit = UserSession.CanPerformAction("artists", "edit");
            bool canDelete = UserSession.CanPerformAction("artists", "delete");
            
            EditArtistButton.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            DeleteArtistButton.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
            
            // Hide the entire panel if both buttons are hidden
            EditDeleteButtonsPanel.Visibility = (canEdit || canDelete) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadArtistsFromDatabase()
        {
            try
            {
                var artists = _artistRepository.GetAllArtists();
                
                // Clear and repopulate existing collections to maintain binding
                AllArtists.Clear();
                FilteredArtists.Clear();
                
                foreach (var artist in artists)
                {
                    AllArtists.Add(artist);
                    FilteredArtists.Add(artist);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading artists from database: {ex.Message}", 
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadSampleData(); // Fallback to sample data
            }
        }

        private void LoadSampleData()
        {
            AllArtists = new ObservableCollection<Artist>
            {
                new Artist
                {
                    Id = 1,
                    Name = "Sarah Martinez",
                    Country = "United States",
                    Description = "Contemporary abstract artist known for bold colors and emotional depth.",
                    Specialization = "Contemporary Abstract",
                    YearsActive = 12,
                    ArtworkCount = 45,
                    Biography = "Sarah Martinez is a renowned contemporary abstract artist whose work explores the intersection of color, emotion, and movement. Her bold use of vibrant palettes and dynamic compositions has earned her international recognition. With over a decade of experience, Sarah has exhibited in prestigious galleries across North America and Europe.",
                    Email = "sarah.martinez@art.com",
                    Phone = "+1 (555) 234-5678"
                },
                new Artist
                {
                    Id = 2,
                    Name = "James Chen",
                    Country = "United States",
                    Description = "Master of traditional oil painting with focus on landscapes and portraits.",
                    Specialization = "Classical Oil Painting",
                    YearsActive = 25,
                    ArtworkCount = 78,
                    Biography = "James Chen is a classically trained artist specializing in oil paintings that capture the beauty of natural landscapes and the depth of human emotion through portraiture. His work demonstrates exceptional technical skill and a deep understanding of light, shadow, and color theory. James has taught at several prestigious art institutions.",
                    Email = "james.chen@art.com",
                    Phone = "+1 (555) 345-6789"
                },
                new Artist
                {
                    Id = 3,
                    Name = "Elena Volkov",
                    Country = "France",
                    Description = "Innovative sculptor combining traditional materials with modern design.",
                    Specialization = "Contemporary Sculpture",
                    YearsActive = 18,
                    ArtworkCount = 34,
                    Biography = "Elena Volkov pushes the boundaries of sculptural art by merging classical techniques with contemporary design principles. Her large-scale installations have been featured in public spaces and museums worldwide. Elena's work often explores themes of transformation, balance, and the relationship between form and space.",
                    Email = "elena.volkov@art.com",
                    Phone = "+33 1 42 34 56 78"
                },
                new Artist
                {
                    Id = 4,
                    Name = "Marco Bellini",
                    Country = "Italy",
                    Description = "Renaissance-inspired painter with meticulous attention to detail.",
                    Specialization = "Classical Renaissance",
                    YearsActive = 30,
                    ArtworkCount = 92,
                    Biography = "Marco Bellini carries forward the great tradition of Italian Renaissance painting with his meticulously detailed works. His paintings demonstrate masterful use of chiaroscuro and perspective, creating depth and drama reminiscent of the old masters. Marco's dedication to classical techniques has made him a leading figure in contemporary realism.",
                    Email = "marco.bellini@art.com",
                    Phone = "+39 06 1234 5678"
                },
                new Artist
                {
                    Id = 5,
                    Name = "Yuki Tanaka",
                    Country = "Japan",
                    Description = "Minimalist artist blending Eastern philosophy with Western techniques.",
                    Specialization = "Minimalist Contemporary",
                    YearsActive = 15,
                    ArtworkCount = 56,
                    Biography = "Yuki Tanaka's work embodies the principles of Japanese minimalism while incorporating Western artistic techniques. Her paintings and installations create contemplative spaces that invite viewers to pause and reflect. Yuki's art explores themes of simplicity, balance, and the beauty found in restraint.",
                    Email = "yuki.tanaka@art.com",
                    Phone = "+81 3 1234 5678"
                },
                new Artist
                {
                    Id = 6,
                    Name = "Raj Patel",
                    Country = "India",
                    Description = "Vibrant mixed-media artist celebrating cultural heritage and diversity.",
                    Specialization = "Mixed Media Contemporary",
                    YearsActive = 10,
                    ArtworkCount = 38,
                    Biography = "Raj Patel creates vibrant mixed-media works that celebrate the rich tapestry of Indian culture while addressing contemporary global themes. His art combines traditional Indian motifs with modern techniques, creating a unique visual language that bridges past and present. Raj's work has been exhibited in galleries across Asia and Europe.",
                    Email = "raj.patel@art.com",
                    Phone = "+91 22 1234 5678"
                },
                new Artist
                {
                    Id = 7,
                    Name = "Sofia Rodriguez",
                    Country = "Spain",
                    Description = "Expressionist painter known for powerful emotional narratives.",
                    Specialization = "Neo-Expressionism",
                    YearsActive = 14,
                    ArtworkCount = 51,
                    Biography = "Sofia Rodriguez's neo-expressionist paintings are characterized by their raw emotional power and bold gestural marks. Her work explores themes of identity, memory, and human connection through vibrant colors and dynamic compositions. Sofia has received numerous awards and her work is held in major private collections.",
                    Email = "sofia.rodriguez@art.com",
                    Phone = "+34 91 123 4567"
                },
                new Artist
                {
                    Id = 8,
                    Name = "Thomas Weber",
                    Country = "Germany",
                    Description = "Photorealist painter with exceptional technical precision.",
                    Specialization = "Photorealism",
                    YearsActive = 20,
                    ArtworkCount = 67,
                    Biography = "Thomas Weber is a master of photorealistic painting, creating works of extraordinary technical precision that blur the line between photography and painting. His subjects range from urban landscapes to intimate portraits, each rendered with meticulous attention to detail. Thomas's work challenges perceptions of reality and representation.",
                    Email = "thomas.weber@art.com",
                    Phone = "+49 30 1234 5678"
                }
            };

            FilteredArtists = new ObservableCollection<Artist>(AllArtists);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterArtists();
        }

        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterArtists();
        }

        private void FilterArtists()
        {
            var searchText = SearchTextBox?.Text?.ToLower() ?? "";
            var selectedCountry = (CountryComboBox?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "All Countries";

            var filtered = AllArtists.Where(a =>
                (string.IsNullOrEmpty(searchText) || (a.Name?.ToLower()?.Contains(searchText) == true)) &&
                (selectedCountry == "All Countries" || a.Country == selectedCountry)
            ).ToList();

            FilteredArtists.Clear();
            foreach (var artist in filtered)
            {
                FilteredArtists.Add(artist);
            }
        }

        private void ArtistCard_Clicked(object sender, Artist artist)
        {
            _selectedArtist = artist;
            
            // Show sidebar with artist details
            DetailArtistName.Text = artist.Name;
            DetailArtistCountry.Text = artist.Country;
            DetailSpecialization.Text = artist.Specialization;
            DetailYearsActive.Text = $"{artist.YearsActive} Years";
            DetailArtworkCount.Text = $"{artist.ArtworkCount} Works";
            DetailBiography.Text = artist.Biography;
            DetailEmail.Text = artist.Email;
            DetailPhone.Text = artist.Phone;

            if (!string.IsNullOrEmpty(artist.ImageUrl))
            {
                DetailArtistImage.Source = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri(artist.ImageUrl, UriKind.RelativeOrAbsolute));
                DetailFallbackIcon.Visibility = Visibility.Collapsed;
            }
            else
            {
                DetailFallbackIcon.Visibility = Visibility.Visible;
            }

            ArtistDetailsSidebar.Visibility = Visibility.Visible;
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            ArtistDetailsSidebar.Visibility = Visibility.Collapsed;
            _selectedArtist = null;
        }

        private void AddArtist_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddArtistWindow();
            addWindow.Owner = Window.GetWindow(this);
            addWindow.ShowDialog();
            
            if (addWindow.IsSaved)
            {
                LoadArtistsFromDatabase();
            }
        }

        private void EditArtist_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArtist == null)
            {
                MessageBox.Show("Please select an artist first.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Create artist object with data for editing
            var artistToEdit = new Artist
            {
                ArtistId = _selectedArtist.ArtistId,
                Name = _selectedArtist.Name,
                Nationality = _selectedArtist.Country,
                ContactEmail = _selectedArtist.Email,
                PhoneNumber = _selectedArtist.Phone,
                Biography = _selectedArtist.Biography,
                Commission = _selectedArtist.Commission,
                BirthDate = _selectedArtist.BirthDate
            };

            var editWindow = new AddArtistWindow(artistToEdit);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();
            
            if (editWindow.IsSaved)
            {
                LoadArtistsFromDatabase();
                ArtistDetailsSidebar.Visibility = Visibility.Collapsed;
            }
        }

        private void DeleteArtist_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArtist == null)
            {
                MessageBox.Show("Please select an artist first.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete artist '{_selectedArtist.Name}'?\n\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _artistRepository.DeleteArtist(_selectedArtist.ArtistId);
                    MessageBox.Show("Artist deleted successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    ArtistDetailsSidebar.Visibility = Visibility.Collapsed;
                    _selectedArtist = null;
                    LoadArtistsFromDatabase();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting artist: {ex.Message}", "Database Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
