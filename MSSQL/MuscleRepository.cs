using Microsoft.Data.SqlClient;
using RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TrainWise.Models;

namespace MSSQL
{
    public class MuscleRepository : IMuscleRepository
    {
        private readonly string _connectionString;

        public MuscleRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<List<Muscle>> GetAllMusclesAsync()
        {
            var muscles = new List<Muscle>();
            var query = "SELECT id, name FROM Muscles ORDER BY name";

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new SqlCommand(query, connection);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                muscles.Add(new Muscle
                (
                    reader.GetInt64(0),
                    reader.GetString(1)
                ));
            }

            return muscles;
        }
    }
}
