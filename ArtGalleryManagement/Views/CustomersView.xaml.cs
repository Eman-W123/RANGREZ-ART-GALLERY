using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Services;

namespace ArtGalleryManagement.Views
{
    public partial class CustomersView : Page
    {
        private readonly CustomerRepository _customerRepository;
        public ObservableCollection<Customer> AllCustomers { get; set; }
        public ObservableCollection<Customer> FilteredCustomers { get; set; }

        public CustomersView()
        {
            InitializeComponent();
            _customerRepository = new CustomerRepository();
            AllCustomers = new ObservableCollection<Customer>();
            FilteredCustomers = new ObservableCollection<Customer>();
            LoadCustomersFromDatabase();
            DataContext = this;
            ApplyRoleBasedAccess();
        }

        private void ApplyRoleBasedAccess()
        {
            // Show/hide buttons based on role
            bool canAdd = UserSession.CanPerformAction("customers", "add");
            bool canEdit = UserSession.CanPerformAction("customers", "edit");
            bool canDelete = UserSession.CanPerformAction("customers", "delete");
            
            AddCustomerButton.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
            EditCustomerButton.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            DeleteCustomerButton.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadCustomersFromDatabase()
        {
            try
            {
                var customers = _customerRepository.GetAllCustomers();
                
                // Clear and repopulate existing collections to maintain binding
                AllCustomers.Clear();
                FilteredCustomers.Clear();
                
                foreach (var customer in customers)
                {
                    AllCustomers.Add(customer);
                    FilteredCustomers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers from database: {ex.Message}", 
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadSampleData(); // Fallback to sample data
            }
        }

        private void LoadSampleData()
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    Id = 1,
                    Name = "Emily Johnson",
                    Email = "emily.johnson@email.com",
                    Phone = "+1 (555) 234-5678",
                    Address = "123 Park Avenue",
                    City = "New York",
                    Country = "USA",
                    TotalPurchases = 5,
                    TotalSpent = 47500m,
                    RegisteredDate = new DateTime(2022, 3, 15),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-001", ArtworkTitle = "Autumn Dreams", Artist = "Isabella Santos", Amount = 12500m, SaleDate = new DateTime(2024, 1, 15) },
                        new Sale { InvoiceNo = "INV-2023-089", ArtworkTitle = "Digital Horizon", Artist = "Chen Wei", Amount = 8500m, SaleDate = new DateTime(2023, 9, 22) },
                        new Sale { InvoiceNo = "INV-2023-034", ArtworkTitle = "Renaissance Echo", Artist = "Sofia Martinez", Amount = 15000m, SaleDate = new DateTime(2023, 4, 10) }
                    }
                },
                new Customer
                {
                    Id = 2,
                    Name = "Marcus Thompson",
                    Email = "marcus.t@artcollector.com",
                    Phone = "+44 20 7946 0958",
                    Address = "78 Kensington Road",
                    City = "London",
                    Country = "UK",
                    TotalPurchases = 8,
                    TotalSpent = 89300m,
                    RegisteredDate = new DateTime(2021, 7, 8),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-012", ArtworkTitle = "Midnight Canvas", Artist = "Amara Okafor", Amount = 18500m, SaleDate = new DateTime(2024, 2, 5) },
                        new Sale { InvoiceNo = "INV-2023-145", ArtworkTitle = "Golden Era", Artist = "Sofia Martinez", Amount = 22000m, SaleDate = new DateTime(2023, 11, 18) },
                        new Sale { InvoiceNo = "INV-2023-098", ArtworkTitle = "Urban Poetry", Artist = "Pierre Dubois", Amount = 14800m, SaleDate = new DateTime(2023, 8, 7) }
                    }
                },
                new Customer
                {
                    Id = 3,
                    Name = "Yuki Tanaka",
                    Email = "yuki.tanaka@gallery.jp",
                    Phone = "+81 3-1234-5678",
                    Address = "45 Shibuya District",
                    City = "Tokyo",
                    Country = "Japan",
                    TotalPurchases = 3,
                    TotalSpent = 28900m,
                    RegisteredDate = new DateTime(2023, 1, 20),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-023", ArtworkTitle = "Serenity Now", Artist = "Chen Wei", Amount = 9500m, SaleDate = new DateTime(2024, 3, 12) },
                        new Sale { InvoiceNo = "INV-2023-187", ArtworkTitle = "Abstract Harmony", Artist = "Isabella Santos", Amount = 10400m, SaleDate = new DateTime(2023, 12, 5) }
                    }
                },
                new Customer
                {
                    Id = 4,
                    Name = "Sofia Almeida",
                    Email = "sofia.almeida@arte.pt",
                    Phone = "+351 21 234 5678",
                    Address = "Rua Augusta 150",
                    City = "Lisbon",
                    Country = "Portugal",
                    TotalPurchases = 6,
                    TotalSpent = 54200m,
                    RegisteredDate = new DateTime(2022, 9, 12),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-008", ArtworkTitle = "Coastal Dreams", Artist = "Pierre Dubois", Amount = 16500m, SaleDate = new DateTime(2024, 1, 28) },
                        new Sale { InvoiceNo = "INV-2023-156", ArtworkTitle = "Renaissance Echo", Artist = "Sofia Martinez", Amount = 19700m, SaleDate = new DateTime(2023, 10, 14) }
                    }
                },
                new Customer
                {
                    Id = 5,
                    Name = "Ahmed Hassan",
                    Email = "ahmed.hassan@artworld.ae",
                    Phone = "+971 4 123 4567",
                    Address = "Palm Jumeirah",
                    City = "Dubai",
                    Country = "UAE",
                    TotalPurchases = 12,
                    TotalSpent = 156800m,
                    RegisteredDate = new DateTime(2020, 5, 3),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-031", ArtworkTitle = "Desert Gold", Artist = "Amara Okafor", Amount = 28500m, SaleDate = new DateTime(2024, 3, 20) },
                        new Sale { InvoiceNo = "INV-2024-015", ArtworkTitle = "Eternal Flame", Artist = "Sofia Martinez", Amount = 32000m, SaleDate = new DateTime(2024, 2, 10) },
                        new Sale { InvoiceNo = "INV-2023-198", ArtworkTitle = "Modern Muse", Artist = "Isabella Santos", Amount = 25300m, SaleDate = new DateTime(2023, 12, 18) }
                    }
                },
                new Customer
                {
                    Id = 6,
                    Name = "Isabella Rossi",
                    Email = "isabella.rossi@arte.it",
                    Phone = "+39 06 1234 5678",
                    Address = "Via Condotti 23",
                    City = "Rome",
                    Country = "Italy",
                    TotalPurchases = 4,
                    TotalSpent = 38700m,
                    RegisteredDate = new DateTime(2022, 11, 25),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-019", ArtworkTitle = "Bella Vita", Artist = "Sofia Martinez", Amount = 14900m, SaleDate = new DateTime(2024, 2, 28) },
                        new Sale { InvoiceNo = "INV-2023-167", ArtworkTitle = "Classical Revival", Artist = "Pierre Dubois", Amount = 12800m, SaleDate = new DateTime(2023, 11, 3) }
                    }
                },
                new Customer
                {
                    Id = 7,
                    Name = "Lucas Silva",
                    Email = "lucas.silva@arte.br",
                    Phone = "+55 11 98765-4321",
                    Address = "Avenida Paulista 1000",
                    City = "São Paulo",
                    Country = "Brazil",
                    TotalPurchases = 7,
                    TotalSpent = 63400m,
                    RegisteredDate = new DateTime(2021, 12, 10),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-027", ArtworkTitle = "Tropical Rhythms", Artist = "Isabella Santos", Amount = 17500m, SaleDate = new DateTime(2024, 3, 15) },
                        new Sale { InvoiceNo = "INV-2024-003", ArtworkTitle = "Carnival Spirit", Artist = "Amara Okafor", Amount = 13900m, SaleDate = new DateTime(2024, 1, 20) },
                        new Sale { InvoiceNo = "INV-2023-178", ArtworkTitle = "Samba Nights", Artist = "Sofia Martinez", Amount = 16000m, SaleDate = new DateTime(2023, 11, 28) }
                    }
                },
                new Customer
                {
                    Id = 8,
                    Name = "Olivia Chen",
                    Email = "olivia.chen@artasia.sg",
                    Phone = "+65 6123 4567",
                    Address = "Orchard Road 88",
                    City = "Singapore",
                    Country = "Singapore",
                    TotalPurchases = 9,
                    TotalSpent = 78600m,
                    RegisteredDate = new DateTime(2021, 4, 18),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-034", ArtworkTitle = "Asian Fusion", Artist = "Chen Wei", Amount = 19800m, SaleDate = new DateTime(2024, 3, 25) },
                        new Sale { InvoiceNo = "INV-2024-021", ArtworkTitle = "Garden City", Artist = "Isabella Santos", Amount = 15700m, SaleDate = new DateTime(2024, 3, 5) },
                        new Sale { InvoiceNo = "INV-2023-189", ArtworkTitle = "Modern Metropolis", Artist = "Pierre Dubois", Amount = 21100m, SaleDate = new DateTime(2023, 12, 8) }
                    }
                },
                new Customer
                {
                    Id = 9,
                    Name = "David Anderson",
                    Email = "d.anderson@collectors.com",
                    Phone = "+1 (310) 555-7890",
                    Address = "Rodeo Drive 456",
                    City = "Los Angeles",
                    Country = "USA",
                    TotalPurchases = 2,
                    TotalSpent = 19500m,
                    RegisteredDate = new DateTime(2023, 8, 5),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-011", ArtworkTitle = "Hollywood Dreams", Artist = "Amara Okafor", Amount = 11000m, SaleDate = new DateTime(2024, 2, 1) },
                        new Sale { InvoiceNo = "INV-2023-201", ArtworkTitle = "Sunset Boulevard", Artist = "Pierre Dubois", Amount = 8500m, SaleDate = new DateTime(2023, 12, 22) }
                    }
                },
                new Customer
                {
                    Id = 10,
                    Name = "Fatima Al-Rashid",
                    Email = "fatima.alrashid@art.qa",
                    Phone = "+974 4444 5678",
                    Address = "The Pearl Qatar",
                    City = "Doha",
                    Country = "Qatar",
                    TotalPurchases = 11,
                    TotalSpent = 124300m,
                    RegisteredDate = new DateTime(2020, 10, 8),
                    PurchaseHistory = new List<Sale>
                    {
                        new Sale { InvoiceNo = "INV-2024-036", ArtworkTitle = "Arabian Nights", Artist = "Amara Okafor", Amount = 26500m, SaleDate = new DateTime(2024, 3, 28) },
                        new Sale { InvoiceNo = "INV-2024-025", ArtworkTitle = "Pearl of the Gulf", Artist = "Sofia Martinez", Amount = 29800m, SaleDate = new DateTime(2024, 3, 10) },
                        new Sale { InvoiceNo = "INV-2024-007", ArtworkTitle = "Desert Rose", Artist = "Chen Wei", Amount = 18000m, SaleDate = new DateTime(2024, 1, 25) }
                    }
                }
            };

            AllCustomers.Clear();
            FilteredCustomers.Clear();
            foreach (var customer in customers)
            {
                AllCustomers.Add(customer);
                FilteredCustomers.Add(customer);
            }
        }

        private void Search_Changed(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var nameFilter = NameSearchBox.Text.ToLower();
            var emailFilter = EmailSearchBox.Text.ToLower();
            var phoneFilter = PhoneSearchBox.Text.ToLower();

            var filtered = AllCustomers.Where(c =>
                (string.IsNullOrEmpty(nameFilter) || (c.Name?.ToLower()?.Contains(nameFilter) == true)) &&
                (string.IsNullOrEmpty(emailFilter) || (c.Email?.ToLower()?.Contains(emailFilter) == true)) &&
                (string.IsNullOrEmpty(phoneFilter) || (c.Phone?.ToLower()?.Contains(phoneFilter) == true))
            );

            FilteredCustomers.Clear();
            foreach (var customer in filtered)
            {
                FilteredCustomers.Add(customer);
            }
        }

        private void CustomersDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer customer)
            {
                ShowCustomerProfile(customer);
            }
        }

        private void ShowCustomerProfile(Customer customer)
        {
            ProfileName.Text = customer.Name;
            ProfileEmail.Text = customer.Email;
            ProfilePhone.Text = customer.Phone;
            ProfileAddress.Text = $"{customer.City}, {customer.Country}";
            ProfileTotalPurchases.Text = customer.TotalPurchases.ToString();
            ProfileTotalSpent.Text = customer.TotalSpent.ToString("C");

            PurchaseHistoryList.ItemsSource = customer.PurchaseHistory;

            CustomerProfileSidebar.Visibility = Visibility.Visible;
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            CustomerProfileSidebar.Visibility = Visibility.Collapsed;
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            var addCustomerWindow = new AddCustomerWindow();
            if (addCustomerWindow.ShowDialog() == true && addCustomerWindow.IsSaved)
            {
                // Refresh from database
                LoadCustomersFromDatabase();
            }
        }

        private void EditCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer customer)
            {
                var editWindow = new AddCustomerWindow(customer);
                if (editWindow.ShowDialog() == true && editWindow.IsSaved)
                {
                    LoadCustomersFromDatabase();
                }
            }
            else
            {
                MessageBox.Show("Please select a customer to edit.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer customer)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete customer '{customer.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _customerRepository.DeleteCustomer(customer.CustomerId);
                        LoadCustomersFromDatabase();
                        CustomerProfileSidebar.Visibility = Visibility.Collapsed;
                        MessageBox.Show("Customer deleted successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting customer: {ex.Message}", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a customer to delete.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
