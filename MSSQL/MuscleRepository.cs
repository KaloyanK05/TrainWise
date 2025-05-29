using Microsoft.Data.SqlClient;
using RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;

namespace MSSQL
{
    public class MuscleRepository : IMuscleRepository
    {
        private readonly SqlConnection _dbConnection;

        public MuscleRepository(SqlConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<Muscle>> GetAllMusclesAsync()
        {
            var muscles = new List<Muscle>();
            var query = "SELECT id, name FROM Muscles ORDER BY name";

            // Safely open the connection only if it's closed
            if (_dbConnection.State != ConnectionState.Open)
                await _dbConnection.OpenAsync();

            using var cmd = new SqlCommand(query, _dbConnection);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                muscles.Add(new Muscle
                {
                    Id = reader.GetInt64(0),
                    Name = reader.GetString(1)
                });
            }

            return muscles;
        }
    }
}
