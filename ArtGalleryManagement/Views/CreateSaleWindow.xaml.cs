using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;

namespace ArtGalleryManagement.Views
{
    public partial class CreateSaleWindow : Window
    {
        private readonly SalesRepository _salesRepository;
        private readonly ArtworkRepository _artworkRepository;
        private List<ArtworkItem> _artworks = new();
        private List<CustomerItem> _customers = new();
        public Sale? NewSale { get; private set; }
        public bool IsSaved { get; private set; }

        // Helper classes for dropdown binding
        public class ArtworkItem
        {
            public int Id { get; set; }
            public string Code { get; set; } = "";
            public string Title { get; set; } = "";
            public string Artist { get; set; } = "";
            public decimal Price { get; set; }
            public string Display => $"{Code} - {Title}";
        }

        public class CustomerItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }

        public CreateSaleWindow()
        {
            InitializeComponent();
            _salesRepository = new SalesRepository();
            _artworkRepository = new ArtworkRepository();
            SaleDatePicker.SelectedDate = DateTime.Now;
            GenerateInvoiceNumber();
            LoadDropdownData();
        }

        // Constructor to pre-select an artwork
        public CreateSaleWindow(int artworkId) : this()
        {
            // Pre-select the artwork if passed
            foreach (ArtworkItem item in ArtworkComboBox.Items)
            {
                if (item.Id == artworkId)
                {
                    ArtworkComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void GenerateInvoiceNumber()
        {
            // Generate invoice number like INV-2025-0001
            string year = DateTime.Now.Year.ToString();
            int random = new Random().Next(1000, 9999);
            InvoiceNoTextBox.Text = $"INV-{year}-{random}";
        }

        private void LoadDropdownData()
        {
            try
            {
                // Load available artworks with artist info
                var artworks = _artworkRepository.GetAllArtworks();
                _artworks = new List<ArtworkItem>();
                foreach (var artwork in artworks)
                {
                    if (artwork.Status == "Available")
                    {
                        _artworks.Add(new ArtworkItem 
                        { 
                            Id = artwork.Id, 
                            Code = artwork.Code,  // Use actual inventory code from database
                            Title = artwork.Title, 
                            Artist = artwork.ArtistName ?? "Unknown",
                            Price = artwork.Price ?? 0 
                        });
                    }
                }

                // Populate artwork ComboBox
                ArtworkComboBox.ItemsSource = _artworks;
                ArtworkComboBox.DisplayMemberPath = "Display";

                if (_artworks.Count == 0)
                {
                    MessageBox.Show("No available artworks for sale.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Load customers
                var customerTuples = _salesRepository.GetCustomers();
                _customers = new List<CustomerItem>();
                foreach (var (id, name) in customerTuples)
                {
                    _customers.Add(new CustomerItem { Id = id, Name = name });
                }

                // Populate customer ComboBox
                CustomerComboBox.ItemsSource = _customers;
                CustomerComboBox.DisplayMemberPath = "Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ArtworkComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ArtworkComboBox.SelectedItem is ArtworkItem artwork)
            {
                ArtworkCodeTextBox.Text = artwork.Code;
                ArtworkTitleTextBox.Text = artwork.Title;
                ArtistTextBox.Text = artwork.Artist;
                AmountTextBox.Text = artwork.Price.ToString("N0");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void CreateSale_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(InvoiceNoTextBox.Text))
            {
                MessageBox.Show("Invoice number is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ArtworkComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an artwork.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CustomerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(AmountTextBox.Text.Replace(",", ""), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var artwork = (ArtworkItem)ArtworkComboBox.SelectedItem;
                var customer = (CustomerItem)CustomerComboBox.SelectedItem;

                string paymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Credit Card";
                string paymentStatus = (PaymentStatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Completed";
                string invoiceNumber = InvoiceNoTextBox.Text.Trim();
                string? notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();

                // Record sale using stored procedure
                int newSaleId = _salesRepository.RecordSale(
                    artwork.Id,
                    customer.Id,
                    amount,
                    paymentMethod,
                    paymentStatus,
                    invoiceNumber,
                    notes
                );

                MessageBox.Show($"Sale recorded successfully!\n\nInvoice: {invoiceNumber}\nSale ID: {newSaleId}", 
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                IsSaved = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error recording sale: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
