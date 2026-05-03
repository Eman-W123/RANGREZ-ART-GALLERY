using System;
using System.Windows.Controls;

namespace ArtGalleryManagement.Services
{
    public static class NavigationService
    {
        private static Frame? _mainFrame;

        public static void Initialize(Frame frame)
        {
            _mainFrame = frame ?? throw new ArgumentNullException(nameof(frame));
        }

        public static void NavigateTo(Page page)
        {
            if (_mainFrame == null)
            {
                throw new InvalidOperationException("NavigationService not initialized. Call Initialize first.");
            }

            _mainFrame.Navigate(page);
        }

        public static void NavigateTo(Type pageType)
        {
            if (_mainFrame == null)
            {
                throw new InvalidOperationException("NavigationService not initialized. Call Initialize first.");
            }

            var page = Activator.CreateInstance(pageType) as Page;
            if (page != null)
            {
                _mainFrame.Navigate(page);
            }
        }

        public static void GoBack()
        {
            if (_mainFrame?.CanGoBack == true)
            {
                _mainFrame.GoBack();
            }
        }

        public static void GoForward()
        {
            if (_mainFrame?.CanGoForward == true)
            {
                _mainFrame.GoForward();
            }
        }

        public static bool CanGoBack => _mainFrame?.CanGoBack ?? false;
        public static bool CanGoForward => _mainFrame?.CanGoForward ?? false;
    }
}
