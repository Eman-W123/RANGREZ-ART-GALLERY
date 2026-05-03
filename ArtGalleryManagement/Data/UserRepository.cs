using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace ArtGalleryManagement.Data
{
    /// <summary>
    /// Repository for User authentication operations.
    /// All methods call stored procedures from the database.
    /// </summary>
    public class UserRepository
    {
        // Store the last logged in user's info
        public int LastLoginUserId { get; private set; }
        public string LastLoginUserRole { get; private set; }

        /// <summary>
        /// Authenticates a user with username and password.
        /// Calls sp_UserLogin stored procedure.
        /// </summary>
        public bool Login(string username, string password)
        {
            string passwordHash = HashPassword(password);

            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("sp_UserLogin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    
                    // Input parameters - must match stored procedure exactly
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password_hash", passwordHash);

                    // Output parameter for login success
                    var loginSuccessParam = new SqlParameter("@login_successful", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(loginSuccessParam);

                    // Output parameter for user ID
                    var userIdParam = new SqlParameter("@user_id", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(userIdParam);

                    // Output parameter for user role
                    var userRoleParam = new SqlParameter("@user_role", SqlDbType.NVarChar, 50)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(userRoleParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    bool success = loginSuccessParam.Value != DBNull.Value && (bool)loginSuccessParam.Value;
                    
                    if (success)
                    {
                        LastLoginUserId = (int)userIdParam.Value;
                        LastLoginUserRole = userRoleParam.Value?.ToString();
                    }

                    return success;
                }
            }
        }

        /// <summary>
        /// Registers a new user in the system.
        /// Calls sp_RegisterUser stored procedure.
        /// </summary>
        public bool Register(string username, string email, string password, string fullName)
        {
            string passwordHash = HashPassword(password);

            try
            {
                using (var connection = Services.DatabaseService.GetConnection())
                {
                    using (var command = new SqlCommand("sp_RegisterUser", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Input parameters - must match stored procedure exactly
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password_hash", passwordHash);
                        command.Parameters.AddWithValue("@full_name", fullName);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@role", "Viewer"); // Default role

                        // Output parameter for new user ID
                        var newUserIdParam = new SqlParameter("@new_user_id", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(newUserIdParam);

                        connection.Open();
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle duplicate username/email errors
                if (ex.Message.Contains("Username already exists") || 
                    ex.Message.Contains("Email already registered"))
                {
                    return false;
                }
                throw;
            }
        }

        /// <summary>
        /// Hashes a password using SHA256.
        /// </summary>
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Gets user information by username.
        /// </summary>
        public (int userId, string fullName, string email, string role) GetUserInfo(string username)
        {
            using (var connection = Services.DatabaseService.GetConnection())
            {
                using (var command = new SqlCommand("SELECT user_id, full_name, email, role FROM Users WHERE username = @Username", connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3)
                            );
                        }
                    }
                }
            }

            return (0, null, null, null);
        }
    }
}
