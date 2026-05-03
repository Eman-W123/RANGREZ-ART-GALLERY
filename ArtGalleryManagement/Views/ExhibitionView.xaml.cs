using System;
using System.Windows;
using System.Windows.Controls;
using ArtGalleryManagement.ViewModels;
using ArtGalleryManagement.Data;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Services;

namespace ArtGalleryManagement.Views
{
    public partial class ExhibitionView : Page
    {
        private readonly ExhibitionRepository _exhibitionRepository;
        private readonly ExhibitionViewModel _viewModel;
        private Exhibition? _selectedExhibition;

        public ExhibitionView()
        {
            InitializeComponent();
            _exhibitionRepository = new ExhibitionRepository();
            _viewModel = new ExhibitionViewModel();
            DataContext = _viewModel;
            ApplyRoleBasedAccess();
        }

        private void ApplyRoleBasedAccess()
        {
            // Show/hide buttons based on role
            bool canAdd = UserSession.CanPerformAction("exhibition", "add");
            bool canEdit = UserSession.CanPerformAction("exhibition", "edit");
            bool canDelete = UserSession.CanPerformAction("exhibition", "delete");
            
            AddExhibitionButton.Visibility = canAdd ? Visibility.Visible : Visibility.Collapsed;
            EditExhibitionButton.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            DeleteExhibitionButton.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ExhibitionsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedExhibition = ExhibitionsListBox.SelectedItem as Exhibition;
        }

        private void AddExhibition_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddExhibitionWindow();
            addWindow.Owner = Window.GetWindow(this);
            addWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            
            if (addWindow.ShowDialog() == true && addWindow.IsSaved)
            {
                // Refresh the exhibitions list
                _viewModel.LoadFromDatabase();
            }
        }

        private void EditExhibition_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedExhibition != null)
            {
                var editWindow = new AddExhibitionWindow(_selectedExhibition);
                editWindow.Owner = Window.GetWindow(this);
                editWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                
                if (editWindow.ShowDialog() == true && editWindow.IsSaved)
                {
                    _viewModel.LoadFromDatabase();
                }
            }
            else
            {
                MessageBox.Show("Please click on an exhibition card first to select it.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteExhibition_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedExhibition != null)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete exhibition '{_selectedExhibition.Title}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _exhibitionRepository.DeleteExhibition(_selectedExhibition.Id);
                        _viewModel.LoadFromDatabase();
                        _selectedExhibition = null;
                        MessageBox.Show("Exhibition deleted successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting exhibition: {ex.Message}", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please click on an exhibition card first to select it.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void SelectExhibition(Exhibition exhibition)
        {
            _selectedExhibition = exhibition;
        }
    }
}
