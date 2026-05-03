using System;
using System.Collections.ObjectModel;
using System.Linq;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private ObservableCollection<Artwork> _newArrivals;
        private readonly ArtworkRepository _artworkRepository;

        // Dashboard metrics
        private int _totalArtists;
        private int _totalArtworks;
        private int _availableArtworks;
        private int _soldArtworks;
        private int _totalCustomers;
        private int _ongoingExhibitions;
        private decimal _totalRevenue;

        public HomeViewModel()
        {
            _newArrivals = new ObservableCollection<Artwork>();
            _artworkRepository = new ArtworkRepository();
            LoadFromDatabase();
            LoadDashboardMetrics();
        }

        public ObservableCollection<Artwork> NewArrivals
        {
            get => _newArrivals;
            set => SetProperty(ref _newArrivals, value);
        }

        // Dashboard properties
        public int TotalArtists
        {
            get => _totalArtists;
            set => SetProperty(ref _totalArtists, value);
        }

        public int TotalArtworks
        {
            get => _totalArtworks;
            set => SetProperty(ref _totalArtworks, value);
        }

        public int AvailableArtworks
        {
            get => _availableArtworks;
            set => SetProperty(ref _availableArtworks, value);
        }

        public int SoldArtworks
        {
            get => _soldArtworks;
            set => SetProperty(ref _soldArtworks, value);
        }

        public int TotalCustomers
        {
            get => _totalCustomers;
            set => SetProperty(ref _totalCustomers, value);
        }

        public int OngoingExhibitions
        {
            get => _ongoingExhibitions;
            set => SetProperty(ref _ongoingExhibitions, value);
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        public string TotalRevenueFormatted => $"${TotalRevenue:N0}";

        private void LoadFromDatabase()
        {
            try
            {
                // Load recent available artworks from database (limit to 8 for home page)
                var allArtworks = _artworkRepository.GetArtworksByStatus("Available");
                var recentArtworks = allArtworks.Take(8).ToList();

                NewArrivals.Clear();
                foreach (var artwork in recentArtworks)
                {
                    NewArrivals.Add(artwork);
                }
            }
            catch (Exception)
            {
                // Fallback to sample data if database fails
                LoadSampleData();
            }
        }

        private void LoadDashboardMetrics()
        {
            try
            {
                using (var connection = Services.DatabaseService.GetConnection())
                {
                    using (var command = new Microsoft.Data.SqlClient.SqlCommand("sp_GetDashboardMetrics", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        connection.Open();

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                TotalArtists = reader.GetInt32(reader.GetOrdinal("total_artists"));
                                TotalArtworks = reader.GetInt32(reader.GetOrdinal("total_artworks"));
                                AvailableArtworks = reader.GetInt32(reader.GetOrdinal("available_artworks"));
                                SoldArtworks = reader.GetInt32(reader.GetOrdinal("sold_artworks"));
                                TotalCustomers = reader.GetInt32(reader.GetOrdinal("total_customers"));
                                OngoingExhibitions = reader.GetInt32(reader.GetOrdinal("ongoing_exhibitions"));
                                TotalRevenue = reader.GetDecimal(reader.GetOrdinal("total_revenue"));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Use default values if database fails
                TotalArtists = 0;
                TotalArtworks = 0;
                AvailableArtworks = 0;
                TotalCustomers = 0;
                OngoingExhibitions = 0;
                TotalRevenue = 0;
            }
        }

        private void LoadSampleData()
        {
            // Sample data for demonstration (fallback)
            NewArrivals.Add(new Artwork
            {
                Id = 1,
                Code = "ART-2024-001",
                Title = "Sunset Dreams",
                Artist = "Emily Richardson",
                Category = "Painting",
                Medium = "Oil on Canvas",
                Size = "24\" x 36\"",
                Price = 2500.00m,
                YearCreated = 2024,
                IsAvailable = true
            });

            NewArrivals.Add(new Artwork
            {
                Id = 2,
                Code = "ART-2024-002",
                Title = "Urban Reflections",
                Artist = "Michael Chen",
                Category = "Photography",
                Medium = "Digital Print",
                Size = "30\" x 40\"",
                Price = 1800.00m,
                YearCreated = 2024,
                IsAvailable = true
            });

            NewArrivals.Add(new Artwork
            {
                Id = 3,
                Code = "ART-2024-003",
                Title = "Abstract Harmony",
                Artist = "Sofia Martinez",
                Category = "Painting",
                Medium = "Acrylic on Canvas",
                Size = "36\" x 48\"",
                Price = 3200.00m,
                YearCreated = 2024,
                IsAvailable = true
            });

            NewArrivals.Add(new Artwork
            {
                Id = 4,
                Code = "ART-2024-004",
                Title = "Coastal Serenity",
                Artist = "James Wilson",
                Category = "Watercolor",
                Medium = "Watercolor",
                Size = "18\" x 24\"",
                Price = 1500.00m,
                YearCreated = 2024,
                IsAvailable = true
            });
        }
    }
}
