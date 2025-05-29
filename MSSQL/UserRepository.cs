using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Helpers;
using Microsoft.Data.SqlClient;
using RepositoryInterfaces;

namespace MSSQL
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnection _dbConnection;

        public UserRepository(SqlConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<(long userId, bool passwordValid)> ValidateUserAsync(string username, string password)
        {
            if (_dbConnection.State != System.Data.ConnectionState.Open)
            {
                await _dbConnection.OpenAsync();
            }

            string query = "SELECT id, password_hash FROM Users WHERE username = @Username";

            using (SqlCommand cmd = new SqlCommand(query, _dbConnection))
            {
                cmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        long userId = reader.GetInt64(0);
                        string storedPasswordHash = reader.GetString(1);

                        bool passwordValid = PasswordHelper.VerifyPassword(password, storedPasswordHash);
                        return (userId, passwordValid);
                    }
                }
            }

            return (0, false);  
        }

        public async Task<long?> RegisterUserAsync(string ?username, string ?email, string ?password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return null;

            try
            {
                if (_dbConnection.State != System.Data.ConnectionState.Open)
                    await _dbConnection.OpenAsync();

                // Check if the user already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE username = @Username OR email = @Email";
                using (var cmd = new SqlCommand(checkQuery, _dbConnection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Email", email);

                    int existingCount = (int)await cmd.ExecuteScalarAsync();
                    if (existingCount > 0)
                        return null; // User already exists
                }

                // Hash password
                string hashedPassword = PasswordHelper.HashPassword(password);

                // Insert user and return the ID
                string insertQuery = @"
                    INSERT INTO Users (username, email, password_hash, created_at)
                    OUTPUT INSERTED.id
                    VALUES (@Username, @Email, @Password, GETDATE())";

                using (var insertCmd = new SqlCommand(insertQuery, _dbConnection))
                {
                    insertCmd.Parameters.AddWithValue("@Username", username);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@Password", hashedPassword);

                    return (long)await insertCmd.ExecuteScalarAsync(); // This retrieves the inserted ID
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
