using System;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Views
{
    public partial class EditSaleWindow : Window
    {
        private readonly SalesRepository _salesRepository;
        private readonly Sale _sale;
        public bool IsSaved { get; private set; }

        public EditSaleWindow(Sale sale)
        {
            InitializeComponent();
            _salesRepository = new SalesRepository();
            _sale = sale;
            LoadSaleData();
        }

        private void LoadSaleData()
        {
            InvoiceLabel.Text = $"Invoice: {_sale.InvoiceNo}";
            ArtworkTextBox.Text = $"{_sale.ArtworkCode} - {_sale.ArtworkTitle}";
            CustomerTextBox.Text = _sale.Customer;
            AmountTextBox.Text = $"PKR {_sale.Amount:N0}";
            NotesTextBox.Text = _sale.Notes ?? "";

            // Set payment status
            foreach (ComboBoxItem item in PaymentStatusComboBox.Items)
            {
                if (item.Content?.ToString() == _sale.PaymentStatus)
                {
                    PaymentStatusComboBox.SelectedItem = item;
                    break;
                }
            }

            // Set payment method
            foreach (ComboBoxItem item in PaymentMethodComboBox.Items)
            {
                if (item.Content?.ToString() == _sale.PaymentMethod)
                {
                    PaymentMethodComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (PaymentStatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment status.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string paymentStatus = ((ComboBoxItem)PaymentStatusComboBox.SelectedItem).Content?.ToString() ?? "Pending";
                string? paymentMethod = PaymentMethodComboBox.SelectedItem != null 
                    ? ((ComboBoxItem)PaymentMethodComboBox.SelectedItem).Content?.ToString() 
                    : null;
                string? notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();

                _salesRepository.UpdateSale(_sale.Id, paymentStatus, paymentMethod, notes);

                MessageBox.Show("Sale updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                IsSaved = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating sale: {ex.Message}", "Database Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
