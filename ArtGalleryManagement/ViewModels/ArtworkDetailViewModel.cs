using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.ViewModels
{
    public class ArtworkDetailViewModel : ViewModelBase
    {
        private Artwork? _artwork;

        public ArtworkDetailViewModel()
        {
            // Will be set when navigating to this view
        }

        public ArtworkDetailViewModel(Artwork artwork)
        {
            Artwork = artwork;
        }

        public Artwork? Artwork
        {
            get => _artwork;
            set => SetProperty(ref _artwork, value);
        }

        public string StatusText => Artwork?.IsAvailable == true ? "Available" : "Sold";
        public string StatusColor => Artwork?.IsAvailable == true ? "#4CAF50" : "#F44336";
    }
}
