using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using ArtGalleryManagement.Models;
using ArtGalleryManagement.Services;

namespace ArtGalleryManagement.Data
{
    public class SalesRepository
    {
        public List<Sale> GetAllSales()
        {
            var sales = new List<Sale>();

            using (var connection = Services.DatabaseService.GetConnection())
            {
                // Using direct query since sp_GetAllSales may not exist
                string query = @"
                    SELECT 
                        s.sale_id,
                        s.invoice_number,
                        a.title as artwork_title,
                        a.inventory_code as artwork_code,
                        ar.name as artist_name,
                        c.name as customer_name,
                        s.amount,
                        s.payment_status,
                        s.sale_date,
                        s.payment_method,
                        s.notes
                    FROM Sales s
                    INNER JOIN Artworks a ON s.artwork_id = a.artwork_id
                    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
                    INNER JOIN Customers c ON s.customer_id = c.customer_id
                    ORDER BY s.sale_date DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new Sale
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("sale_id")),
                                InvoiceNo = reader.IsDBNull(reader.GetOrdinal("invoice_number")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("invoice_number")),
                                ArtworkTitle = reader.IsDBNull(reader.GetOrdinal("artwork_title")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("artwork_title")),
                                ArtworkCode = reader.IsDBNull(reader.GetOrdinal("artwork_code")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("artwork_code")),
                                Artist = reader.IsDBNull(reader.GetOrdinal("artist_name")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("artist_name")),
                                Customer = reader.IsDBNull(reader.GetOrdinal("customer_name")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("customer_name")),
                                Amount = reader.GetDecimal(reader.GetOrdinal("amount")),
                                PaymentStatus = reader.IsDBNull(reader.GetOrdinal("payment_status")) 
                                    ? "Pending" 
                                    : reader.GetString(reader.GetOrdinal("payment_status")),
                                SaleDate = reader.GetDateTime(reader.GetOrdinal("sale_date")),
                                PaymentMethod = reader.IsDBNull(reader.GetOrdinal("payment_method")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("payment_method")),
                                Notes = reader.IsDBNull(reader.GetOrdinal("notes")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("notes"))
                            });
                        }
                    }
                }
            }

            return sales;
        }

        public decimal GetTotalRevenue()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT ISNULL(SUM(amount), 0) FROM Sales WHERE payment_status = 'Completed'";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    var result = command.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        public int GetTotalSalesCount()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Sales";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public int GetPendingSalesCount()
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Sales WHERE payment_status = 'Pending'";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Records a new sale using sp_RecordSale stored procedure.
        /// </summary>
        public int RecordSale(int artworkId, int customerId, decimal amount, 
            string paymentMethod, string paymentStatus, string invoiceNumber, string? notes)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_RecordSale", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@artwork_id", artworkId);
                    command.Parameters.AddWithValue("@customer_id", customerId);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@payment_method", paymentMethod);
                    command.Parameters.AddWithValue("@payment_status", paymentStatus);
                    command.Parameters.AddWithValue("@invoice_number", invoiceNumber);
                    command.Parameters.AddWithValue("@notes", (object?)notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@created_by", UserSession.Username);

                    var outputParam = new SqlParameter("@new_sale_id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();
                    
                    // Handle case where output parameter might be DBNull
                    if (outputParam.Value == null || outputParam.Value == DBNull.Value)
                    {
                        throw new Exception("Sale was not recorded. The database did not return a valid sale ID.");
                    }
                    return (int)outputParam.Value;
                }
            }
        }

        /// <summary>
        /// Gets available artworks for sale dropdown.
        /// </summary>
        public List<(int Id, string Code, string Title, decimal Price)> GetAvailableArtworks()
        {
            var artworks = new List<(int Id, string Code, string Title, decimal Price)>();
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"SELECT artwork_id, inventory_code, title, price 
                                FROM Artworks WHERE status = 'Available' ORDER BY title";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            artworks.Add((
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetDecimal(3)
                            ));
                        }
                    }
                }
            }
            return artworks;
        }

        /// <summary>
        /// Gets all customers for sale dropdown.
        /// </summary>
        public List<(int Id, string Name)> GetCustomers()
        {
            var customers = new List<(int Id, string Name)>();
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = "SELECT customer_id, name FROM Customers WHERE is_active = 1 ORDER BY name";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customers.Add((reader.GetInt32(0), reader.GetString(1)));
                        }
                    }
                }
            }
            return customers;
        }

        /// <summary>
        /// Updates a sale's payment status using sp_UpdateSale stored procedure.
        /// </summary>
        public void UpdateSale(int saleId, string paymentStatus, string? paymentMethod = null, string? notes = null)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_UpdateSale", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@sale_id", saleId);
                    command.Parameters.AddWithValue("@payment_status", paymentStatus);
                    command.Parameters.AddWithValue("@payment_method", (object?)paymentMethod ?? DBNull.Value);
                    command.Parameters.AddWithValue("@notes", (object?)notes ?? DBNull.Value);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Deletes a sale and restores artwork to Available status using sp_DeleteSale.
        /// </summary>
        public void DeleteSale(int saleId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_DeleteSale", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@sale_id", saleId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Gets a single sale by ID.
        /// </summary>
        public Sale? GetSaleById(int saleId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                string query = @"
                    SELECT 
                        s.sale_id,
                        s.invoice_number,
                        s.artwork_id,
                        a.title as artwork_title,
                        a.inventory_code as artwork_code,
                        ar.name as artist_name,
                        s.customer_id,
                        c.name as customer_name,
                        s.amount,
                        s.payment_status,
                        s.sale_date,
                        s.payment_method,
                        s.notes
                    FROM Sales s
                    INNER JOIN Artworks a ON s.artwork_id = a.artwork_id
                    INNER JOIN Artists ar ON a.artist_id = ar.artist_id
                    INNER JOIN Customers c ON s.customer_id = c.customer_id
                    WHERE s.sale_id = @sale_id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@sale_id", saleId);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Sale
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("sale_id")),
                                InvoiceNo = reader.GetString(reader.GetOrdinal("invoice_number")),
                                ArtworkTitle = reader.GetString(reader.GetOrdinal("artwork_title")),
                                ArtworkCode = reader.GetString(reader.GetOrdinal("artwork_code")),
                                Artist = reader.GetString(reader.GetOrdinal("artist_name")),
                                Customer = reader.GetString(reader.GetOrdinal("customer_name")),
                                Amount = reader.GetDecimal(reader.GetOrdinal("amount")),
                                PaymentStatus = reader.GetString(reader.GetOrdinal("payment_status")),
                                SaleDate = reader.GetDateTime(reader.GetOrdinal("sale_date")),
                                PaymentMethod = reader.IsDBNull(reader.GetOrdinal("payment_method")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("payment_method")),
                                Notes = reader.IsDBNull(reader.GetOrdinal("notes")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("notes"))
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
