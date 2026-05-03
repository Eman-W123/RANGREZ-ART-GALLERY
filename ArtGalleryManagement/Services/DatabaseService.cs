using Microsoft.Data.SqlClient;
using System;
using System.Configuration;

namespace ArtGalleryManagement.Services
{
    /// <summary>
    /// Manages database connections for the Art Gallery application.
    /// Provides centralized connection string management and connection creation.
    /// </summary>
    public static class DatabaseService
    {
        // Connection string for local SQL Server instance
        // Configured for localhost (default instance)
        private static readonly string ConnectionString = 
            "Server=localhost;" +
            "Database=RangrezGallery;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;" +
            "Connection Timeout=30;";

        /// <summary>
        /// Creates and returns a new SQL connection.
        /// The caller is responsible for disposing the connection.
        /// </summary>
        /// <returns>A new SqlConnection instance</returns>
        public static SqlConnection GetConnection()
        {
            try
            {
                var connection = new SqlConnection(ConnectionString);
                return connection;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Failed to create database connection: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tests the database connection to ensure it's working.
        /// </summary>
        /// <returns>True if connection successful, false otherwise</returns>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return connection.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the current connection string (for debugging/display purposes only).
        /// </summary>
        public static string GetConnectionString()
        {
            return ConnectionString;
        }
    }
}
