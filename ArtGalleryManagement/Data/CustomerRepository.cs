using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using ArtGalleryManagement.Models;

namespace ArtGalleryManagement.Data
{
    /// <summary>
    /// Repository for Customer data operations.
    /// All methods call stored procedures from the database.
    /// </summary>
    public class CustomerRepository
    {
        /// <summary>
        /// Retrieves all customers from the database.
        /// Calls sp_GetAllCustomers stored procedure.
        /// </summary>
        public List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();

            try
            {
                using (var connection = Services.DatabaseService.GetConnection())
                {
                    using (var command = new SqlCommand("sp_GetAllCustomers", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(new Customer
                                {
                                    CustomerId = reader.GetInt32(reader.GetOrdinal("customer_id")),
                                    Name = reader.GetString(reader.GetOrdinal("name")),
                                    Email = reader.IsDBNull(reader.GetOrdinal("email")) 
                                        ? null 
                                        : reader.GetString(reader.GetOrdinal("email")),
                                    PhoneNumber = reader.IsDBNull(reader.GetOrdinal("phone")) 
                                        ? null 
                                        : reader.GetString(reader.GetOrdinal("phone")),
                                    Phone = reader.IsDBNull(reader.GetOrdinal("phone")) 
                                        ? null 
                                        : reader.GetString(reader.GetOrdinal("phone")),
                                    Address = reader.IsDBNull(reader.GetOrdinal("address")) 
                                        ? null 
                                        : reader.GetString(reader.GetOrdinal("address")),
                                    City = reader.IsDBNull(reader.GetOrdinal("city")) 
                                        ? string.Empty 
                                        : reader.GetString(reader.GetOrdinal("city")),
                                    Country = reader.IsDBNull(reader.GetOrdinal("country")) 
                                        ? string.Empty 
                                        : reader.GetString(reader.GetOrdinal("country")),
                                    TotalPurchases = reader.GetInt32(reader.GetOrdinal("total_purchases")),
                                    TotalSpent = reader.GetDecimal(reader.GetOrdinal("total_spent"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading customers: {ex.Message}");
            }

            return customers;
        }

        /// <summary>
        /// Adds a new customer to the database.
        /// Calls sp_AddCustomer stored procedure.
        /// </summary>
        public int AddCustomer(Customer customer)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_AddCustomer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@name", customer.Name);
                    command.Parameters.AddWithValue("@email", (object?)customer.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@phone", (object?)customer.PhoneNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue("@address", (object?)customer.Address ?? DBNull.Value);
                    command.Parameters.AddWithValue("@city", (object?)customer.City ?? DBNull.Value);
                    command.Parameters.AddWithValue("@country", (object?)customer.Country ?? "Pakistan");
                    command.Parameters.AddWithValue("@customer_type", "Individual");
                    command.Parameters.AddWithValue("@preferred_contact", "Email");
                    command.Parameters.AddWithValue("@notes", DBNull.Value);

                    var outputParam = new SqlParameter("@new_customer_id", SqlDbType.Int)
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
        /// Updates an existing customer.
        /// Calls sp_UpdateCustomer stored procedure.
        /// </summary>
        public void UpdateCustomer(Customer customer)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_UpdateCustomer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@customer_id", customer.CustomerId);
                    command.Parameters.AddWithValue("@name", customer.Name);
                    command.Parameters.AddWithValue("@email", (object?)customer.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@phone", (object?)customer.PhoneNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue("@address", (object?)customer.Address ?? DBNull.Value);
                    command.Parameters.AddWithValue("@city", (object?)customer.City ?? DBNull.Value);
                    command.Parameters.AddWithValue("@country", (object?)customer.Country ?? DBNull.Value);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Deletes a customer from the database (soft delete).
        /// </summary>
        public void DeleteCustomer(int customerId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                // Soft delete - set is_active = 0
                string query = "UPDATE Customers SET is_active = 0 WHERE customer_id = @customer_id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@customer_id", customerId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Gets customer by ID.
        /// Calls sp_GetCustomerByID stored procedure.
        /// </summary>
        public Customer GetCustomerById(int customerId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_GetCustomerByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerID", customerId);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer
                            {
                                CustomerId = reader.GetInt32(reader.GetOrdinal("customer_id")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) 
                                    ? null 
                                    : reader.GetString(reader.GetOrdinal("email")),
                                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("phone")) 
                                    ? null 
                                    : reader.GetString(reader.GetOrdinal("phone")),
                                Phone = reader.IsDBNull(reader.GetOrdinal("phone")) 
                                    ? null 
                                    : reader.GetString(reader.GetOrdinal("phone")),
                                Address = reader.IsDBNull(reader.GetOrdinal("address")) 
                                    ? null 
                                    : reader.GetString(reader.GetOrdinal("address")),
                                City = reader.IsDBNull(reader.GetOrdinal("city")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("city")),
                                Country = reader.IsDBNull(reader.GetOrdinal("country")) 
                                    ? string.Empty 
                                    : reader.GetString(reader.GetOrdinal("country")),
                                TotalPurchases = 0,  // Not returned by this SP, will be calculated
                                TotalSpent = 0      // Not returned by this SP, will be calculated
                            };
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Gets customer purchase history with analytics.
        /// Calls sp_GetCustomerPurchaseHistory stored procedure.
        /// </summary>
        public DataTable GetCustomerPurchaseHistory(int customerId)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_GetCustomerPurchaseHistory", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerID", customerId);

                    var dataTable = new DataTable();
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                    return dataTable;
                }
            }
        }
    }
}
