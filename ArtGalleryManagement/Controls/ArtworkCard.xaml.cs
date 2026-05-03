using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Controls
{
    public partial class ArtworkCard : UserControl
    {
        public static readonly DependencyProperty ArtworkProperty =
            DependencyProperty.Register(
                nameof(Artwork),
                typeof(Artwork),
                typeof(ArtworkCard),
                new PropertyMetadata(null, OnArtworkChanged));

        public Artwork? Artwork
        {
            get => (Artwork?)GetValue(ArtworkProperty);
            set => SetValue(ArtworkProperty, value);
        }

        public event EventHandler<Artwork>? ArtworkClicked;

        public ArtworkCard()
        {
            InitializeComponent();
        }

        private static void OnArtworkChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ArtworkCard card && e.NewValue is Artwork artwork)
            {
                // Set DataContext for XAML bindings to work
                card.DataContext = artwork;
                card.UpdateCardData(artwork);
            }
        }

        private void UpdateCardData(Artwork artwork)
        {
            if (artwork == null) return;
            
            // Update image - handle missing files gracefully
            if (!string.IsNullOrEmpty(artwork.ImagePath))
            {
                try
                {
                    string imagePath = artwork.ImagePath;
                    
                    // Check if file exists before loading
                    if (System.IO.File.Exists(imagePath))
                    {
                        var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                        bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        ArtworkImage.Source = bitmap;
                    }
                }
                catch
                {
                    // Failed to load image - placeholder will be shown
                }
            }

            // Update text fields
            TitleText.Text = artwork.Title ?? string.Empty;
            ArtistText.Text = artwork.Artist ?? string.Empty;
            SizeText.Text = artwork.Size ?? string.Empty;
            CodeText.Text = artwork.Code ?? string.Empty;
        }

        private void Card_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var hoverIn = (Storyboard)Resources["HoverIn"];
            hoverIn.Begin();
        }

        private void Card_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var hoverOut = (Storyboard)Resources["HoverOut"];
            hoverOut.Begin();
        }

        private void Card_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Artwork != null)
            {
                ArtworkClicked?.Invoke(this, Artwork);
            }
        }
    }
}
