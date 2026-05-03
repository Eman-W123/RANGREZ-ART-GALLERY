using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Data
{
    /// <summary>
    /// Repository for Artwork data operations.
    /// Connects to the Artworks table in the database.
    /// </summary>
    public class ArtworkRepository
    {
        /// <summary>
        /// Maps a SqlDataReader row to an Artwork object.
        /// </summary>
        private Artwork MapReaderToArtwork(SqlDataReader reader)
        {
            var status = reader.IsDBNull(reader.GetOrdinal("status")) 
                ? "Available" 
                : reader.GetString(reader.GetOrdinal("status"));
            var artistName = reader.IsDBNull(reader.GetOrdinal("artist_name")) 
                ? null 
                : reader.GetString(reader.GetOrdinal("artist_name"));
            
            // Get image path if available
            string? imagePath = null;
            try
            {
                var imageOrdinal = reader.GetOrdinal("image_path");
                if (!reader.IsDBNull(imageOrdinal))
                {
                    imagePath = reader.GetString(imageOrdinal);
                }
            }
            catch
            { 
                // image_path column not in query - that's OK
            }
            
            return new Artwork
            {
                Id = reader.GetInt32(reader.GetOrdinal("artwork_id")),
                Code = reader.IsDBNull(reader.GetOrdinal("inventory_code")) 
                    ? string.Empty 
                    : reader.GetString(reader.GetOrdinal("inventory_code")),
                Title = reader.GetString(reader.GetOrdinal("title")),
                Artist = artistName,
                ArtistName = artistName,
                Medium = reader.IsDBNull(reader.GetOrdinal("medium")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("medium")),
                Size = reader.IsDBNull(reader.GetOrdinal("dimensions")) 
                    ? string.Empty 
                    : reader.GetString(reader.GetOrdinal("dimensions")),
                Price = reader.IsDBNull(reader.GetOrdinal("price")) 
                    ? (decimal?)null 
                    : reader.GetDecimal(reader.GetOrdinal("price")),
                Status = status,
                Description = reader.IsDBNull(reader.GetOrdinal("description")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("description")),
                YearCreated = reader.IsDBNull(reader.GetOrdinal("year_created")) 
                    ? (int?)null 
                    : reader.GetInt32(reader.GetOrdinal("year_created")),
                IsAvailable = status == "Available",
                ImagePath = imagePath
            };
        }

        /// <summary>
        /// Gets all artworks from database with artist names and primary image.
        /// </summary>
        public List<Artwork> GetAllArtworks()
        {
            var artworks = new List<Artwork>();

            using (var connection = Services.DatabaseService.GetConnection())
            {
                // JOIN with Artists table to get artist name and ArtworkImages for primary image
                string query = @"
                    SELECT 
                        a.artwork_id,
                        a.inventory_code,
                        a.title,
                        ar.name as artist_name,
                        a.medium,
                        a.dimensions,
                        a.price,
                        a.status,
                        a.description,
                        YEAR(a.creation_date) as year_created,
                        img.file_path as image_path
                    FROM Artworks a
                    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
                    LEFT JOIN ArtworkImages img ON a.artwork_id = img.artwork_id AND img.is_primary = 1
                    ORDER BY a.title";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            artworks.Add(MapReaderToArtwork(reader));
                        }
                    }
                }
            }

            return artworks;
        }

        /// <summary>
        /// Gets artworks filtered by status (Available, Sold, etc.)
        /// </summary>
        public List<Artwork> GetArtworksByStatus(string status)
        {
            var artworks = new List<Artwork>();

            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT 
                        a.artwork_id,
                        a.inventory_code,
                        a.title,
                        ar.name as artist_name,
                        a.medium,
                        a.dimensions,
                        a.price,
                        a.status,
                        a.description,
                        YEAR(a.creation_date) as year_created,
                        img.file_path as image_path
                    FROM Artworks a
                    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
                    LEFT JOIN ArtworkImages img ON a.artwork_id = img.artwork_id AND img.is_primary = 1
                    WHERE a.status = @Status
                    ORDER BY a.title";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            artworks.Add(MapReaderToArtwork(reader));
                        }
                    }
                }
            }

            return artworks;
        }

        /// <summary>
        /// Gets total count of artworks.
        /// </summary>
        public int GetTotalCount()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Artworks";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Gets count of available artworks.
        /// </summary>
        public int GetAvailableCount()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Artworks WHERE status = 'Available'";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Adds a new artwork using sp_AddArtwork stored procedure.
        /// </summary>
        public int AddArtwork(Artwork artwork, int artistId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_AddArtwork", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@title", artwork.Title);
                    command.Parameters.AddWithValue("@inventory_code", artwork.Code);
                    command.Parameters.AddWithValue("@artist_id", artistId);
                    command.Parameters.AddWithValue("@creation_date", artwork.YearCreated.HasValue 
                        ? new DateTime(artwork.YearCreated.Value, 1, 1) 
                        : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@medium", (object?)artwork.Medium ?? DBNull.Value);
                    command.Parameters.AddWithValue("@dimensions", (object?)artwork.Size ?? DBNull.Value);
                    command.Parameters.AddWithValue("@price", artwork.Price ?? 0);
                    command.Parameters.AddWithValue("@location_id", DBNull.Value);
                    command.Parameters.AddWithValue("@description", (object?)artwork.Description ?? DBNull.Value);

                    var outputParam = new SqlParameter("@new_artwork_id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();
                    return (int)outputParam.Value;
                }
            }
        }

        /// <summary>
        /// Updates an existing artwork using sp_UpdateArtwork stored procedure.
        /// </summary>
        public void UpdateArtwork(Artwork artwork)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_UpdateArtwork", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@artwork_id", artwork.Id);
                    command.Parameters.AddWithValue("@title", artwork.Title);
                    command.Parameters.AddWithValue("@creation_date", artwork.YearCreated.HasValue 
                        ? new DateTime(artwork.YearCreated.Value, 1, 1) 
                        : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@medium", (object?)artwork.Medium ?? DBNull.Value);
                    command.Parameters.AddWithValue("@dimensions", (object?)artwork.Size ?? DBNull.Value);
                    command.Parameters.AddWithValue("@price", artwork.Price ?? 0);
                    command.Parameters.AddWithValue("@status", (object?)artwork.Status ?? "Available");
                    command.Parameters.AddWithValue("@description", (object?)artwork.Description ?? DBNull.Value);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Deletes an artwork using sp_DeleteArtwork stored procedure.
        /// </summary>
        public void DeleteArtwork(int artworkId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_DeleteArtwork", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@artwork_id", artworkId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Gets list of all artists for dropdown selection.
        /// </summary>
        public List<(int Id, string Name)> GetArtistsForDropdown()
        {
            var artists = new List<(int Id, string Name)>();
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT artist_id, name FROM Artists WHERE is_active = 1 ORDER BY name";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            artists.Add((reader.GetInt32(0), reader.GetString(1)));
                        }
                    }
                }
            }
            return artists;
        }
    }
}
