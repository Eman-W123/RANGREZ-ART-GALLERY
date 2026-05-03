using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Services;

namespace ArtGalleryManagement.Views
{
    public partial class SalesView : Page
    {
        private readonly SalesRepository _salesRepository;
        public ObservableCollection<Sale> AllSales { get; set; } = new();
        public ObservableCollection<Sale> FilteredSales { get; set; } = new();
        private string _selectedStatus = "All";

        public SalesView()
        {
            InitializeComponent();
            _salesRepository = new SalesRepository();
            LoadSalesFromDatabase();
            DataContext = this;
            ApplyRoleBasedAccess();
        }

        private void ApplyRoleBasedAccess()
        {
            // Show/hide buttons based on role
            bool canAdd = UserSession.CanPerformAction("sales", "add");
            bool canEdit = UserSession.CanPerformAction("sales", "edit");
            bool canDelete = UserSession.CanPerformAction("sales", "delete");
            
            CreateSaleButton.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
            EditSaleButton.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            DeleteSaleButton.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadSalesFromDatabase()
        {
            try
            {
                var sales = _salesRepository.GetAllSales();
                
                // Clear and repopulate existing collections to maintain binding
                AllSales.Clear();
                FilteredSales.Clear();
                
                foreach (var sale in sales)
                {
                    AllSales.Add(sale);
                    FilteredSales.Add(sale);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales from database: {ex.Message}", 
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadSampleData(); // Fallback to sample data
            }
        }

        private void LoadSampleData()
        {
            AllSales = new ObservableCollection<Sale>
            {
                new Sale
                {
                    Id = 1,
                    InvoiceNo = "INV-2025-001",
                    ArtworkTitle = "Sunset Dreams",
                    ArtworkCode = "ART-001",
                    Artist = "Sarah Martinez",
                    Customer = "John Anderson",
                    Amount = 3500.00m,
                    PaymentStatus = "Completed",
                    SaleDate = new DateTime(2025, 12, 5),
                    PaymentMethod = "Credit Card"
                },
                new Sale
                {
                    Id = 2,
                    InvoiceNo = "INV-2025-002",
                    ArtworkTitle = "Urban Reflections",
                    ArtworkCode = "ART-002",
                    Artist = "James Chen",
                    Customer = "Emily Roberts",
                    Amount = 4200.00m,
                    PaymentStatus = "Completed",
                    SaleDate = new DateTime(2025, 12, 3),
                    PaymentMethod = "Bank Transfer"
                },
                new Sale
                {
                    Id = 3,
                    InvoiceNo = "INV-2025-003",
                    ArtworkTitle = "Abstract Harmony",
                    ArtworkCode = "ART-003",
                    Artist = "Elena Volkov",
                    Customer = "Michael Chen",
                    Amount = 5800.00m,
                    PaymentStatus = "Pending",
                    SaleDate = new DateTime(2025, 12, 8),
                    PaymentMethod = "Pending"
                },
                new Sale
                {
                    Id = 4,
                    InvoiceNo = "INV-2025-004",
                    ArtworkTitle = "Coastal Serenity",
                    ArtworkCode = "ART-004",
                    Artist = "Marco Bellini",
                    Customer = "Sarah Williams",
                    Amount = 2900.00m,
                    PaymentStatus = "Completed",
                    SaleDate = new DateTime(2025, 12, 1),
                    PaymentMethod = "Cash"
                },
                new Sale
                {
                    Id = 5,
                    InvoiceNo = "INV-2025-005",
                    ArtworkTitle = "Mountain Vista",
                    ArtworkCode = "ART-005",
                    Artist = "Yuki Tanaka",
                    Customer = "David Thompson",
                    Amount = 6500.00m,
                    PaymentStatus = "Completed",
                    SaleDate = new DateTime(2025, 11, 28),
                    PaymentMethod = "Credit Card"
                },
                new Sale
                {
                    Id = 6,
                    InvoiceNo = "INV-2025-006",
                    ArtworkTitle = "City Lights",
                    ArtworkCode = "ART-006",
                    Artist = "Raj Patel",
                    Customer = "Lisa Martinez",
                    Amount = 3200.00m,
                    PaymentStatus = "Refunded",
                    SaleDate = new DateTime(2025, 11, 25),
                    PaymentMethod = "Credit Card"
                },
                new Sale
                {
                    Id = 7,
                    InvoiceNo = "INV-2025-007",
                    ArtworkTitle = "Golden Hour",
                    ArtworkCode = "ART-007",
                    Artist = "Sofia Rodriguez",
                    Customer = "James Wilson",
                    Amount = 4800.00m,
                    PaymentStatus = "Pending",
                    SaleDate = new DateTime(2025, 12, 9),
                    PaymentMethod = "Pending"
                },
                new Sale
                {
                    Id = 8,
                    InvoiceNo = "INV-2025-008",
                    ArtworkTitle = "Eternal Spring",
                    ArtworkCode = "ART-008",
                    Artist = "Thomas Weber",
                    Customer = "Anna Kim",
                    Amount = 7200.00m,
                    PaymentStatus = "Completed",
                    SaleDate = new DateTime(2025, 11, 30),
                    PaymentMethod = "Bank Transfer"
                },
                new Sale
                {
                    Id = 9,
                    InvoiceNo = "INV-2025-009",
                    ArtworkTitle = "Midnight Symphony",
                    ArtworkCode = "ART-009",
                    Artist = "Sarah Martinez",
                    Customer = "Robert Brown",
                    Amount = 5500.00m,
                    PaymentStatus = "Completed",
                    SaleDate = new DateTime(2025, 12, 7),
                    PaymentMethod = "Credit Card"
                },
                new Sale
                {
                    Id = 10,
                    InvoiceNo = "INV-2025-010",
                    ArtworkTitle = "Ocean Dreams",
                    ArtworkCode = "ART-010",
                    Artist = "James Chen",
                    Customer = "Patricia Davis",
                    Amount = 3900.00m,
                    PaymentStatus = "Pending",
                    SaleDate = new DateTime(2025, 12, 10),
                    PaymentMethod = "Pending"
                }
            };

            FilteredSales = new ObservableCollection<Sale>(AllSales);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void DateFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilter_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is string status)
            {
                _selectedStatus = status;

                // Reset all filters to default style
                AllFilter.Background = Brushes.Transparent;
                CompletedFilter.Background = Brushes.Transparent;
                PendingFilter.Background = Brushes.Transparent;
                RefundedFilter.Background = Brushes.Transparent;

                // Highlight selected filter
                border.Background = (SolidColorBrush)FindResource("GoldBrush");

                ApplyFilters();
            }
        }

        private void ApplyFilters()
        {
            var searchText = SearchTextBox?.Text?.ToLower() ?? "";
            var dateFrom = DateFromPicker?.SelectedDate;
            var dateTo = DateToPicker?.SelectedDate;

            var filtered = AllSales.Where(s =>
            {
                // Search filter - with null checks
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                    (s.InvoiceNo?.ToLower()?.Contains(searchText) == true) ||
                    (s.ArtworkCode?.ToLower()?.Contains(searchText) == true) ||
                    (s.ArtworkTitle?.ToLower()?.Contains(searchText) == true) ||
                    (s.Customer?.ToLower()?.Contains(searchText) == true);

                // Date filter
                bool matchesDate = (!dateFrom.HasValue || s.SaleDate >= dateFrom.Value) &&
                                  (!dateTo.HasValue || s.SaleDate <= dateTo.Value);

                // Status filter
                bool matchesStatus = _selectedStatus == "All" || s.PaymentStatus == _selectedStatus;

                return matchesSearch && matchesDate && matchesStatus;
            }).ToList();

            FilteredSales.Clear();
            foreach (var sale in filtered)
            {
                FilteredSales.Add(sale);
            }
        }

        private void CreateSale_Click(object sender, RoutedEventArgs e)
        {
            var createSaleWindow = new CreateSaleWindow();
            createSaleWindow.Owner = Window.GetWindow(this);
            createSaleWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            
            if (createSaleWindow.ShowDialog() == true && createSaleWindow.IsSaved)
            {
                // Refresh from database
                LoadSalesFromDatabase();
            }
        }

        private void EditSale_Click(object sender, RoutedEventArgs e)
        {
            if (SalesDataGrid.SelectedItem is Sale sale)
            {
                var editWindow = new EditSaleWindow(sale);
                editWindow.Owner = Window.GetWindow(this);
                editWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                
                if (editWindow.ShowDialog() == true && editWindow.IsSaved)
                {
                    LoadSalesFromDatabase();
                }
            }
            else
            {
                MessageBox.Show("Please select a sale to edit.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteSale_Click(object sender, RoutedEventArgs e)
        {
            if (SalesDataGrid.SelectedItem is Sale sale)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete sale '{sale.InvoiceNo}'?\n\nThis will restore the artwork '{sale.ArtworkTitle}' to Available status.",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _salesRepository.DeleteSale(sale.Id);
                        LoadSalesFromDatabase();
                        MessageBox.Show("Sale deleted and artwork restored to Available.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting sale: {ex.Message}", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a sale to delete.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
