using System;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;

namespace ArtGalleryManagement.Views
{
    public partial class AddCustomerWindow : Window
    {
        private readonly CustomerRepository _customerRepository;
        private readonly Customer? _editingCustomer;
        public Customer? NewCustomer { get; private set; }
        public bool IsSaved { get; private set; }

        public AddCustomerWindow()
        {
            InitializeComponent();
            _customerRepository = new CustomerRepository();
            _editingCustomer = null;
        }

        // Constructor for editing
        public AddCustomerWindow(Customer customer) : this()
        {
            _editingCustomer = customer;
            Title = "Edit Customer";
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            if (_editingCustomer == null) return;
            
            NameTextBox.Text = _editingCustomer.Name;
            EmailTextBox.Text = _editingCustomer.Email;
            PhoneTextBox.Text = _editingCustomer.PhoneNumber ?? _editingCustomer.Phone;
            AddressTextBox.Text = _editingCustomer.Address;
            CityTextBox.Text = _editingCustomer.City;
            
            // Try to select country
            foreach (ComboBoxItem item in CountryComboBox.Items)
            {
                if (item.Content?.ToString() == _editingCustomer.Country)
                {
                    CountryComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Customer Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Email Address is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return;
            }

            if (!IsValidEmail(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return;
            }

            // Validate Pakistani phone format
            if (!string.IsNullOrWhiteSpace(PhoneTextBox.Text) && !IsValidPakistaniPhone(PhoneTextBox.Text))
            {
                MessageBox.Show("Phone number must start with +92 or 03 (Pakistani format).", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }

            try
            {
                var customer = _editingCustomer ?? new Customer();
                customer.Name = NameTextBox.Text.Trim();
                customer.Email = EmailTextBox.Text.Trim();
                customer.PhoneNumber = PhoneTextBox.Text.Trim();
                customer.Phone = PhoneTextBox.Text.Trim();
                customer.Address = AddressTextBox.Text.Trim();
                customer.City = CityTextBox.Text.Trim();
                customer.Country = ((ComboBoxItem)CountryComboBox.SelectedItem)?.Content?.ToString() ?? "Pakistan";

                if (_editingCustomer == null)
                {
                    // Add new customer
                    int newId = _customerRepository.AddCustomer(customer);
                    customer.CustomerId = newId;
                    NewCustomer = customer;
                    MessageBox.Show("Customer added successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Update existing customer
                    _customerRepository.UpdateCustomer(customer);
                    NewCustomer = customer;
                    MessageBox.Show("Customer updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                IsSaved = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving customer: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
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

        private bool IsValidPakistaniPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true;
            phone = phone.Trim();
            return phone.StartsWith("+92") || phone.StartsWith("03") || phone.StartsWith("+");
        }
    }
}
