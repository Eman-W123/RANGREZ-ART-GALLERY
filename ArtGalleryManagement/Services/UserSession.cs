using System;

namespace ArtGalleryManagement.Services
{
    /// <summary>
    /// Static class to manage user session and role-based access control.
    /// </summary>
    public static class UserSession
    {
        // User session properties
        public static int UserId { get; private set; }
        public static string Username { get; private set; } = string.Empty;
        public static string FullName { get; private set; } = string.Empty;
        public static string Role { get; private set; } = string.Empty;
        public static bool IsLoggedIn { get; private set; }

        // Role check properties
        public static bool IsAdmin => Role == "Admin";
        public static bool IsManager => Role == "Manager";
        public static bool IsCurator => Role == "Curator";
        public static bool IsSalesStaff => Role == "Sales Staff";
        public static bool IsViewer => Role == "Viewer";

        // Combined role checks for permissions
        public static bool IsAdminOrManager => IsAdmin || IsManager;
        public static bool CanManageArtistsAndArtworks => IsAdminOrManager || IsCurator;
        public static bool CanManageSalesAndCustomers => IsAdminOrManager || IsSalesStaff;
        public static bool CanViewReports => IsAdminOrManager;
        public static bool CanDelete => IsAdminOrManager || IsCurator; // Sales Staff cannot delete
        public static bool CanEdit => !IsViewer; // Viewers cannot edit anything
        public static bool CanAdd => !IsViewer; // Viewers cannot add anything

        // Event to notify when session changes
        public static event Action? SessionChanged;

        /// <summary>
        /// Login and set user session
        /// </summary>
        public static void Login(int userId, string username, string fullName, string role)
        {
            UserId = userId;
            Username = username;
            FullName = fullName;
            Role = role;
            IsLoggedIn = true;
            SessionChanged?.Invoke();
        }

        /// <summary>
        /// Logout and clear session
        /// </summary>
        public static void Logout()
        {
            UserId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
            IsLoggedIn = false;
            SessionChanged?.Invoke();
        }

        /// <summary>
        /// Check if user has access to a specific feature
        /// </summary>
        public static bool HasAccessTo(string feature)
        {
            if (!IsLoggedIn) return false;

            return feature.ToLower() switch
            {
                "artists" => IsAdminOrManager || IsCurator || IsViewer,
                "collection" => IsAdminOrManager || IsCurator || IsViewer,
                "exhibition" => IsAdminOrManager || IsCurator || IsViewer,
                "sales" => IsAdminOrManager || IsSalesStaff || IsViewer,
                "customers" => IsAdminOrManager || IsSalesStaff || IsViewer,
                "reports" => IsAdminOrManager,
                "home" => true,
                "about" => true,
                "contact" => true,
                _ => false
            };
        }

        /// <summary>
        /// Check if user can perform a specific action on a feature
        /// </summary>
        public static bool CanPerformAction(string feature, string action)
        {
            if (!IsLoggedIn || IsViewer) return false;

            bool canAccess = HasAccessTo(feature);
            if (!canAccess) return false;

            return action.ToLower() switch
            {
                "add" => feature.ToLower() switch
                {
                    "artists" or "collection" or "exhibition" => CanManageArtistsAndArtworks,
                    "sales" or "customers" => CanManageSalesAndCustomers,
                    _ => false
                },
                "edit" => feature.ToLower() switch
                {
                    "artists" or "collection" or "exhibition" => CanManageArtistsAndArtworks,
                    "sales" or "customers" => CanManageSalesAndCustomers,
                    _ => false
                },
                "delete" => feature.ToLower() switch
                {
                    "artists" or "collection" or "exhibition" => CanManageArtistsAndArtworks,
                    "sales" or "customers" => IsAdminOrManager, // Sales Staff cannot delete
                    _ => false
                },
                _ => false
            };
        }
    }
}
