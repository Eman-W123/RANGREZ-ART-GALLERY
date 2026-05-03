using System;
using System.Windows;

namespace ArtGalleryManagement
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Global exception handler
            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
            {
                var ex = (Exception)args.ExceptionObject;
                MessageBox.Show($"Unhandled Exception: {ex.Message}\n\n{ex.StackTrace}", 
                    "Application Error", MessageBoxButton.OK, MessageBoxImage.Error);
            };
            
            DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show($"Dispatcher Exception: {args.Exception.Message}\n\n{args.Exception.StackTrace}", 
                    "Application Error", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };
        }
    }
}
