using System;
using System.Collections.ObjectModel;
using System.Windows;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Data;

namespace ArtGalleryManagement.ViewModels
{
    public class ExhibitionViewModel : ViewModelBase
    {
        private readonly ExhibitionRepository _exhibitionRepository;
        private ObservableCollection<Exhibition> _exhibitions;

        public ExhibitionViewModel()
        {
            _exhibitions = new ObservableCollection<Exhibition>();
            _exhibitionRepository = new ExhibitionRepository();
            LoadFromDatabase();
        }

        public ObservableCollection<Exhibition> Exhibitions
        {
            get => _exhibitions;
            set => SetProperty(ref _exhibitions, value);
        }

        public void LoadFromDatabase()
        {
            try
            {
                var exhibitions = _exhibitionRepository.GetAllExhibitions();
                Exhibitions = new ObservableCollection<Exhibition>(exhibitions);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading exhibitions: {ex.Message}");
            }
        }
    }
}
