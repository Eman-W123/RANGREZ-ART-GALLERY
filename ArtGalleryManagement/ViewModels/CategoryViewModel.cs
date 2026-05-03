using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.ViewModels
{
    public class CategoryViewModel : ViewModelBase
    {
        private ObservableCollection<Artwork> _artworks;
        private ObservableCollection<Artwork> _filteredArtworks;
        private string _categoryTitle;
        private string _filterText;

        public CategoryViewModel()
        {
            _artworks = new ObservableCollection<Artwork>();
            _filteredArtworks = new ObservableCollection<Artwork>();
            _categoryTitle = "PAINTING";
            _filterText = string.Empty;

            FilterCommand = new RelayCommand(ExecuteFilter);
            ClearCommand = new RelayCommand(ExecuteClear);
        }

        public ObservableCollection<Artwork> Artworks
        {
            get => _artworks;
            set => SetProperty(ref _artworks, value);
        }

        public ObservableCollection<Artwork> FilteredArtworks
        {
            get => _filteredArtworks;
            set => SetProperty(ref _filteredArtworks, value);
        }

        public string CategoryTitle
        {
            get => _categoryTitle;
            set => SetProperty(ref _categoryTitle, value);
        }

        public string FilterText
        {
            get => _filterText;
            set => SetProperty(ref _filterText, value);
        }

        public ICommand FilterCommand { get; }
        public ICommand ClearCommand { get; }

        private void ExecuteFilter(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(FilterText))
            {
                FilteredArtworks = new ObservableCollection<Artwork>(Artworks);
            }
            else
            {
                var filtered = Artworks.Where(a => 
                    a.Code.Contains(FilterText, System.StringComparison.OrdinalIgnoreCase) ||
                    a.Title.Contains(FilterText, System.StringComparison.OrdinalIgnoreCase))
                    .ToList();
                
                FilteredArtworks = new ObservableCollection<Artwork>(filtered);
            }
        }

        private void ExecuteClear(object? parameter)
        {
            FilterText = string.Empty;
            FilteredArtworks = new ObservableCollection<Artwork>(Artworks);
        }
    }
}
