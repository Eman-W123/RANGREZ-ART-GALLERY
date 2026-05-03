// FIXED ArtistRepository.cs - Copy this entire content and replace the file

using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Data
{
    public class ArtistRepository
    {
        public List<Artist> GetAllArtists()
        {
            var artists = new List<Artist>();
            try
            {
                using (var connection = Services.DatabaseService.GetConnection())
                {
                    using (var command = new SqlCommand("sp_GetAllArtists", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var birthYear = reader.IsDBNull(reader.GetOrdinal("birth_year")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("birth_year"));
                                artists.Add(new Artist
                                {
                                    ArtistId = reader.GetInt32(reader.GetOrdinal("artist_id")),
                                    Name = reader.GetString(reader.GetOrdinal("name")),
                                    Biography = reader.IsDBNull(reader.GetOrdinal("biography")) ? null : reader.GetString(reader.GetOrdinal("biography")),
                                    BirthDate = birthYear.HasValue ? new DateTime(birthYear.Value, 1, 1) : (DateTime?)null,
                                    Nationality = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString(reader.GetOrdinal("country")),
                                    ContactEmail = reader.IsDBNull(reader.GetOrdinal("contact_email")) ? null : reader.GetString(reader.GetOrdinal("contact_email")),
                                    PhoneNumber = reader.IsDBNull(reader.GetOrdinal("contact_phone")) ? null : reader.GetString(reader.GetOrdinal("contact_phone")),
                                    Status = "Active",
                                    Commission = reader.GetDecimal(reader.GetOrdinal("commission_rate"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading artists: {ex.Message}");
            }
            return artists;
        }

        public int AddArtist(Artist artist)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_AddArtist", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@name", artist.Name);
                    command.Parameters.AddWithValue("@country", (object?)artist.Nationality ?? "Pakistan");
                    command.Parameters.AddWithValue("@birth_year", artist.BirthDate.HasValue ? artist.BirthDate.Value.Year : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@biography", (object?)artist.Biography ?? DBNull.Value);
                    command.Parameters.AddWithValue("@commission_rate", artist.Commission);
                    command.Parameters.AddWithValue("@contact_email", (object?)artist.ContactEmail ?? DBNull.Value);
                    command.Parameters.AddWithValue("@contact_phone", (object?)artist.PhoneNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue("@bank_details", DBNull.Value);
                    
                    var outputParam = new SqlParameter("@new_artist_id", SqlDbType.Int)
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

        public void UpdateArtist(Artist artist)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_UpdateArtist", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@artist_id", artist.ArtistId);
                    command.Parameters.AddWithValue("@name", artist.Name);
                    command.Parameters.AddWithValue("@country", (object?)artist.Nationality ?? DBNull.Value);
                    command.Parameters.AddWithValue("@birth_year", artist.BirthDate.HasValue ? artist.BirthDate.Value.Year : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@biography", (object?)artist.Biography ?? DBNull.Value);
                    command.Parameters.AddWithValue("@commission_rate", artist.Commission);
                    command.Parameters.AddWithValue("@contact_email", (object?)artist.ContactEmail ?? DBNull.Value);
                    command.Parameters.AddWithValue("@contact_phone", (object?)artist.PhoneNumber ?? DBNull.Value);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteArtist(int artistId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_DeleteArtist", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@artist_id", artistId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Artist> SearchArtists(string searchTerm)
        {
            var artists = new List<Artist>();
            try
            {
                using (var connection = Services.DatabaseService.GetConnection())
                {
                    using (var command = new SqlCommand("sp_SearchArtists", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@search_term", searchTerm);
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var birthYear = reader.IsDBNull(reader.GetOrdinal("birth_year")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("birth_year"));
                                artists.Add(new Artist
                                {
                                    ArtistId = reader.GetInt32(reader.GetOrdinal("artist_id")),
                                    Name = reader.GetString(reader.GetOrdinal("name")),
                                    Biography = null, // sp_SearchArtists doesn't return biography
                                    BirthDate = birthYear.HasValue ? new DateTime(birthYear.Value, 1, 1) : (DateTime?)null,
                                    Nationality = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString(reader.GetOrdinal("country")),
                                    ContactEmail = reader.IsDBNull(reader.GetOrdinal("contact_email")) ? null : reader.GetString(reader.GetOrdinal("contact_email")),
                                    PhoneNumber = reader.IsDBNull(reader.GetOrdinal("contact_phone")) ? null : reader.GetString(reader.GetOrdinal("contact_phone")),
                                    Status = reader.GetBoolean(reader.GetOrdinal("is_active")) ? "Active" : "Inactive",
                                    Commission = reader.GetDecimal(reader.GetOrdinal("commission_rate"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error searching artists: {ex.Message}");
            }
            return artists;
        }

        public Artist GetArtistById(int artistId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_GetArtistByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ArtistID", artistId);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var birthYear = reader.IsDBNull(reader.GetOrdinal("birth_year")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("birth_year"));
                            return new Artist
                            {
                                ArtistId = reader.GetInt32(reader.GetOrdinal("artist_id")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                Biography = reader.IsDBNull(reader.GetOrdinal("biography")) ? null : reader.GetString(reader.GetOrdinal("biography")),
                                BirthDate = birthYear.HasValue ? new DateTime(birthYear.Value, 1, 1) : (DateTime?)null,
                                Nationality = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString(reader.GetOrdinal("country")),
                                ContactEmail = reader.IsDBNull(reader.GetOrdinal("contact_email")) ? null : reader.GetString(reader.GetOrdinal("contact_email")),
                                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("contact_phone")) ? null : reader.GetString(reader.GetOrdinal("contact_phone")),
                                Status = "Active",
                                Commission = reader.GetDecimal(reader.GetOrdinal("commission_rate"))
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
