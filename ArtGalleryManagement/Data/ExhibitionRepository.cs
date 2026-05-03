using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Data
{
    /// <summary>
    /// Repository for Exhibition data operations.
    /// Connects to the Exhibitions table in the database.
    /// </summary>
    public class ExhibitionRepository
    {
        /// <summary>
        /// Gets all exhibitions from database with artwork counts.
        /// </summary>
        public List<Exhibition> GetAllExhibitions()
        {
            var exhibitions = new List<Exhibition>();

            using (var connection = Services.DatabaseService.GetConnection())
            {
                // Query with LEFT JOIN to count artworks in each exhibition
                string query = @"
                    SELECT 
                        e.exhibition_id,
                        e.name,
                        e.exhibition_type,
                        e.start_date,
                        e.end_date,
                        e.location,
                        e.description,
                        e.curator_name,
                        e.status,
                        COUNT(ae.artwork_id) as artwork_count
                    FROM Exhibitions e
                    LEFT JOIN Artwork_Exhibitions ae ON e.exhibition_id = ae.exhibition_id
                    GROUP BY e.exhibition_id, e.name, e.exhibition_type, e.start_date, 
                             e.end_date, e.location, e.description, e.curator_name, e.status
                    ORDER BY e.start_date DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var exhibition = MapReaderToExhibition(reader);
                            exhibition.ArtworkCount = reader.GetInt32(reader.GetOrdinal("artwork_count"));
                            exhibitions.Add(exhibition);
                        }
                    }
                }
            }

            return exhibitions;
        }

        /// <summary>
        /// Gets exhibitions filtered by status.
        /// </summary>
        public List<Exhibition> GetExhibitionsByStatus(string status)
        {
            var exhibitions = new List<Exhibition>();

            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT 
                        exhibition_id,
                        name,
                        exhibition_type,
                        start_date,
                        end_date,
                        location,
                        description,
                        curator_name,
                        status
                    FROM Exhibitions
                    WHERE status = @Status
                    ORDER BY start_date DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            exhibitions.Add(MapReaderToExhibition(reader));
                        }
                    }
                }
            }

            return exhibitions;
        }

        /// <summary>
        /// Gets ongoing and upcoming exhibitions.
        /// </summary>
        public List<Exhibition> GetActiveExhibitions()
        {
            var exhibitions = new List<Exhibition>();

            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT 
                        exhibition_id,
                        name,
                        exhibition_type,
                        start_date,
                        end_date,
                        location,
                        description,
                        curator_name,
                        status
                    FROM Exhibitions
                    WHERE status IN ('Ongoing', 'Planned')
                    ORDER BY start_date";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            exhibitions.Add(MapReaderToExhibition(reader));
                        }
                    }
                }
            }

            return exhibitions;
        }

        /// <summary>
        /// Gets total count of exhibitions.
        /// </summary>
        public int GetTotalCount()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Exhibitions";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Gets count of ongoing exhibitions.
        /// </summary>
        public int GetOngoingCount()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Exhibitions WHERE status = 'Ongoing'";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Gets all artworks displayed in a specific exhibition.
        /// Uses the Artwork_Exhibitions junction table.
        /// </summary>
        public List<Artwork> GetArtworksForExhibition(int exhibitionId)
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
                        ae.display_location,
                        ae.display_start,
                        ae.display_end
                    FROM Artwork_Exhibitions ae
                    INNER JOIN Artworks a ON ae.artwork_id = a.artwork_id
                    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
                    WHERE ae.exhibition_id = @ExhibitionId
                    ORDER BY a.title";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExhibitionId", exhibitionId);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            artworks.Add(new Artwork
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("artwork_id")),
                                Code = reader.IsDBNull(reader.GetOrdinal("inventory_code")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("inventory_code")),
                                Title = reader.GetString(reader.GetOrdinal("title")),
                                ArtistName = reader.IsDBNull(reader.GetOrdinal("artist_name")) 
                                    ? null 
                                    : reader.GetString(reader.GetOrdinal("artist_name")),
                                Medium = reader.IsDBNull(reader.GetOrdinal("medium")) 
                                    ? null 
                                    : reader.GetString(reader.GetOrdinal("medium")),
                                Size = reader.IsDBNull(reader.GetOrdinal("dimensions")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("dimensions")),
                                Price = reader.IsDBNull(reader.GetOrdinal("price")) 
                                    ? (decimal?)null 
                                    : reader.GetDecimal(reader.GetOrdinal("price")),
                                Status = reader.IsDBNull(reader.GetOrdinal("status")) 
                                    ? "Available" 
                                    : reader.GetString(reader.GetOrdinal("status"))
                            });
                        }
                    }
                }
            }

            return artworks;
        }

        /// <summary>
        /// Maps a SqlDataReader row to an Exhibition object.
        /// </summary>
        private Exhibition MapReaderToExhibition(SqlDataReader reader)
        {
            var location = reader.IsDBNull(reader.GetOrdinal("location")) 
                ? null 
                : reader.GetString(reader.GetOrdinal("location"));
                
            var title = reader.GetString(reader.GetOrdinal("name"));
            var imagePath = GetExhibitionImagePath(title);
                
            return new Exhibition
            {
                Id = reader.GetInt32(reader.GetOrdinal("exhibition_id")),
                Title = title,
                ExhibitionType = reader.IsDBNull(reader.GetOrdinal("exhibition_type")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("exhibition_type")),
                StartDate = reader.GetDateTime(reader.GetOrdinal("start_date")),
                EndDate = reader.GetDateTime(reader.GetOrdinal("end_date")),
                Location = location,
                Venue = location,  // Set Venue same as Location
                Description = reader.IsDBNull(reader.GetOrdinal("description")) 
                    ? string.Empty 
                    : reader.GetString(reader.GetOrdinal("description")),
                Curator = reader.IsDBNull(reader.GetOrdinal("curator_name")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("curator_name")),
                Status = reader.IsDBNull(reader.GetOrdinal("status")) 
                    ? "Planned" 
                    : reader.GetString(reader.GetOrdinal("status")),
                CoverImagePath = imagePath
            };
        }

        /// <summary>
        /// Maps exhibition names to their corresponding image files.
        /// </summary>
        private string? GetExhibitionImagePath(string exhibitionName)
        {
            // Map exhibition names to image files
            var imageMap = new Dictionary<string, string?>
            {
                { "Modern Masters of Pakistan", "Modern Masters of Pakistan.jpeg" },
                { "Contemporary Calligraphy: Tradition & Innovation", "Contemporary Calligraphy.jpeg" },
                { "Women in Pakistani Art", "Women in Pakistani Art.jpeg" },
                { "Lahore School: Landscapes of Memory", "Lahore School Landscapes of Memory.jpeg" },
                { "Digital Futures: Pakistani New Media", null }, // No image available
                { "Miniature Today: Reinventing Tradition", "Miniature Today Reinventing Tradition.jpeg" },
                { "Sadequain: The Eternal Rebel", "Sadequain The Eternal Rebel.jpeg" },
                { "Sculpture Garden 2024", "Sculpture Garden 2024.jpeg" },
                { "Emerging Voices 2024", "Emerging Voices 2024.jpeg" },
                { "Karachi Contemporary", "Karachi Contemporary.jpeg" }
            };
            
            if (imageMap.TryGetValue(exhibitionName, out var fileName) && fileName != null)
            {
                // Create absolute path for WPF Image binding
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var fullPath = Path.Combine(baseDir, "images", "artworks", "Exhibitions", fileName);
                
                // Debug output
                System.Diagnostics.Debug.WriteLine($"Exhibition: {exhibitionName}");
                System.Diagnostics.Debug.WriteLine($"File: {fileName}");
                System.Diagnostics.Debug.WriteLine($"Full path: {fullPath}");
                System.Diagnostics.Debug.WriteLine($"File exists: {File.Exists(fullPath)}");
                
                // Return as file URI for WPF
                if (File.Exists(fullPath))
                {
                    return new Uri(fullPath).AbsoluteUri;
                }
            }
            
            return null;
        }

        /// <summary>
        /// Adds a new exhibition using sp_AddExhibition stored procedure.
        /// </summary>
        public int AddExhibition(Exhibition exhibition)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_AddExhibition", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@name", exhibition.Title);
                    command.Parameters.AddWithValue("@exhibition_type", (object?)exhibition.ExhibitionType ?? "Solo");
                    command.Parameters.AddWithValue("@start_date", exhibition.StartDate);
                    command.Parameters.AddWithValue("@end_date", exhibition.EndDate);
                    command.Parameters.AddWithValue("@location", (object?)exhibition.Location ?? DBNull.Value);
                    command.Parameters.AddWithValue("@description", (object?)exhibition.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@curator_name", (object?)exhibition.Curator ?? DBNull.Value);

                    var outputParam = new SqlParameter("@new_exhibition_id", System.Data.SqlDbType.Int)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();
                    return (int)outputParam.Value;
                }
            }
        }

        /// <summary>
        /// Updates an existing exhibition.
        /// </summary>
        public void UpdateExhibition(Exhibition exhibition)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    UPDATE Exhibitions 
                    SET name = @name,
                        exhibition_type = @exhibition_type,
                        start_date = @start_date,
                        end_date = @end_date,
                        location = @location,
                        description = @description,
                        curator_name = @curator_name,
                        status = @status
                    WHERE exhibition_id = @exhibition_id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@exhibition_id", exhibition.Id);
                    command.Parameters.AddWithValue("@name", exhibition.Title);
                    command.Parameters.AddWithValue("@exhibition_type", (object?)exhibition.ExhibitionType ?? "Solo");
                    command.Parameters.AddWithValue("@start_date", exhibition.StartDate);
                    command.Parameters.AddWithValue("@end_date", exhibition.EndDate);
                    command.Parameters.AddWithValue("@location", (object?)exhibition.Location ?? DBNull.Value);
                    command.Parameters.AddWithValue("@description", (object?)exhibition.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@curator_name", (object?)exhibition.Curator ?? DBNull.Value);
                    command.Parameters.AddWithValue("@status", (object?)exhibition.Status ?? "Planned");

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Deletes an exhibition.
        /// </summary>
        public void DeleteExhibition(int exhibitionId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                // First remove artwork associations
                string deleteArtworks = "DELETE FROM Artwork_Exhibitions WHERE exhibition_id = @exhibition_id";
                using (var cmd = new SqlCommand(deleteArtworks, connection))
                {
                    cmd.Parameters.AddWithValue("@exhibition_id", exhibitionId);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "DELETE FROM Exhibitions WHERE exhibition_id = @exhibition_id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@exhibition_id", exhibitionId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
