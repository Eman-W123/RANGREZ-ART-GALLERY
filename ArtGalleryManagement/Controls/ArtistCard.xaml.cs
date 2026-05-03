using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Controls
{
    public partial class ArtistCard : UserControl
    {
        public static readonly DependencyProperty ArtistProperty =
            DependencyProperty.Register("Artist", typeof(Artist), typeof(ArtistCard), 
                new PropertyMetadata(null, OnArtistChanged));

        public Artist Artist
        {
            get { return (Artist)GetValue(ArtistProperty); }
            set { SetValue(ArtistProperty, value); }
        }

        public event EventHandler<Artist>? ArtistClicked;

        public ArtistCard()
        {
            InitializeComponent();
        }

        private static void OnArtistChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var card = (ArtistCard)d;
            if (e.NewValue is Artist artist)
            {
                card.ArtistName.Text = artist.Name;
                card.ArtistCountry.Text = artist.Country;
                card.ArtistDescription.Text = artist.Description;

                if (!string.IsNullOrEmpty(artist.ImageUrl))
                {
                    card.ArtistImage.Source = new System.Windows.Media.Imaging.BitmapImage(
                        new Uri(artist.ImageUrl, UriKind.RelativeOrAbsolute));
                    card.FallbackIcon.Visibility = Visibility.Collapsed;
                }
                else
                {
                    card.FallbackIcon.Visibility = Visibility.Visible;
                }
            }
        }

        private void Card_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var storyboard = (Storyboard)FindResource("HoverIn");
            storyboard.Begin();
        }

        private void Card_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var storyboard = (Storyboard)FindResource("HoverOut");
            storyboard.Begin();
        }

        private void Card_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ArtistClicked?.Invoke(this, Artist);
        }
    }
}
