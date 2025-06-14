using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using RepositoryInterfaces;
using TrainWise.Helpers;

namespace MSSQL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<(long userId, bool passwordValid)> ValidateUserAsync(string username, string password)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT id, password_hash FROM Users WHERE username = @Username";

            await using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Username", username);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                long userId = reader.GetInt64(0);
                string storedPasswordHash = reader.GetString(1);

                bool passwordValid = PasswordHelper.VerifyPassword(password, storedPasswordHash);
                return (userId, passwordValid);
            }

            return (0, false);
        }

        public async Task<long?> RegisterUserAsync(string? username, string? email, string? password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return null;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // Check if the user already exists
            string checkQuery = "SELECT COUNT(*) FROM Users WHERE username = @Username OR email = @Email";

            await using (var cmd = new SqlCommand(checkQuery, connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Email", email);

                int existingCount = (int)(await cmd.ExecuteScalarAsync() ?? 0);
                if (existingCount > 0)
                    return null; // User already exists
            }

            string hashedPassword = PasswordHelper.HashPassword(password);

            // Insert user and return the ID
            string insertQuery = @"
                INSERT INTO Users (username, email, password_hash, created_at)
                OUTPUT INSERTED.id
                VALUES (@Username, @Email, @Password, GETDATE())";

            await using var insertCmd = new SqlCommand(insertQuery, connection);
            insertCmd.Parameters.AddWithValue("@Username", username);
            insertCmd.Parameters.AddWithValue("@Email", email);
            insertCmd.Parameters.AddWithValue("@Password", hashedPassword);

            var insertedIdObj = await insertCmd.ExecuteScalarAsync();

            return insertedIdObj is not null ? (long)insertedIdObj : null;
        }
    }
}
