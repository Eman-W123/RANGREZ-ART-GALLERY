using System;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Views
{
    public partial class AddExhibitionWindow : Window
    {
        private readonly ExhibitionRepository _exhibitionRepository;
        private readonly Exhibition? _editingExhibition;
        public bool IsSaved { get; private set; }

        // Constructor for adding new exhibition
        public AddExhibitionWindow()
        {
            InitializeComponent();
            _exhibitionRepository = new ExhibitionRepository();
            _editingExhibition = null;
            StartDatePicker.SelectedDate = DateTime.Now;
            EndDatePicker.SelectedDate = DateTime.Now.AddDays(30);
        }

        // Constructor for editing existing exhibition
        public AddExhibitionWindow(Exhibition exhibition) : this()
        {
            _editingExhibition = exhibition;
            WindowTitle.Text = "EDIT EXHIBITION";
            LoadExhibitionData();
        }

        private void LoadExhibitionData()
        {
            if (_editingExhibition == null) return;

            NameTextBox.Text = _editingExhibition.Title;
            LocationTextBox.Text = _editingExhibition.Location ?? "";
            CuratorTextBox.Text = _editingExhibition.Curator ?? "";
            DescriptionTextBox.Text = _editingExhibition.Description ?? "";
            StartDatePicker.SelectedDate = _editingExhibition.StartDate;
            EndDatePicker.SelectedDate = _editingExhibition.EndDate;

            // Set exhibition type
            foreach (ComboBoxItem item in TypeComboBox.Items)
            {
                if (item.Content?.ToString() == _editingExhibition.ExhibitionType)
                {
                    TypeComboBox.SelectedItem = item;
                    break;
                }
            }

            // Set status
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content?.ToString() == _editingExhibition.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Exhibition name is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            if (StartDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Start date is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("End date is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EndDatePicker.SelectedDate < StartDatePicker.SelectedDate)
            {
                MessageBox.Show("End date cannot be before start date.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var exhibition = _editingExhibition ?? new Exhibition();
                exhibition.Title = NameTextBox.Text.Trim();
                exhibition.ExhibitionType = ((ComboBoxItem)TypeComboBox.SelectedItem)?.Content?.ToString() ?? "Solo";
                exhibition.StartDate = StartDatePicker.SelectedDate.Value;
                exhibition.EndDate = EndDatePicker.SelectedDate.Value;
                exhibition.Location = string.IsNullOrWhiteSpace(LocationTextBox.Text) ? null : LocationTextBox.Text.Trim();
                exhibition.Venue = exhibition.Location;
                exhibition.Curator = string.IsNullOrWhiteSpace(CuratorTextBox.Text) ? null : CuratorTextBox.Text.Trim();
                exhibition.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim();
                exhibition.Status = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content?.ToString() ?? "Planned";

                if (_editingExhibition == null)
                {
                    _exhibitionRepository.AddExhibition(exhibition);
                    MessageBox.Show("Exhibition added successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _exhibitionRepository.UpdateExhibition(exhibition);
                    MessageBox.Show("Exhibition updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                IsSaved = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving exhibition: {ex.Message}", "Database Error", 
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
