using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using TrainWise.Models;
using System.Data.Common;
using RepositoryInterfaces;

namespace MSSQL
{
    public class ExerciseRepository : IExerciseRepository
    {
        private readonly SqlConnection _dbConnection;

        public ExerciseRepository(SqlConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }


        public async Task<(bool Success, string? ErrorMessage)> CreateExerciseAsync(string name, string description, long userId, List<long> muscleIds)
        {
            await _dbConnection.OpenAsync();

            var checkQuery = @"
                SELECT COUNT(*) 
                FROM Exercises 
                WHERE name = @Name OR description = @Description AND user_id = @UserId";

            using (var checkCmd = new SqlCommand(checkQuery, _dbConnection))
            {
                checkCmd.Parameters.AddWithValue("@Name", name);
                checkCmd.Parameters.AddWithValue("@Description", description);
                checkCmd.Parameters.AddWithValue("@UserId", userId);

                int count = (int)await checkCmd.ExecuteScalarAsync();
                if (count > 0)
                {
                    return (false, "You already have this exercise.");
                }
            }

            string insertQuery = @"
                INSERT INTO Exercises (user_id, name, description, is_precoded) 
                VALUES (@UserId, @Name, @Description, 0);
                SELECT CAST(SCOPE_IDENTITY() AS bigint);";

            long exerciseId;

            using (var insertCmd = new SqlCommand(insertQuery, _dbConnection))
            {
                insertCmd.Parameters.AddWithValue("@UserId", userId);
                insertCmd.Parameters.AddWithValue("@Name", name);
                insertCmd.Parameters.AddWithValue("@Description", description);

                exerciseId = (long)await insertCmd.ExecuteScalarAsync();
            }

            var insertMuscleQuery = "INSERT INTO Exercise_Muscles (exercise_id, muscle_id) VALUES (@ExerciseId, @MuscleId)";
            foreach (var muscleId in muscleIds)
            {
                using var muscleCmd = new SqlCommand(insertMuscleQuery, _dbConnection);
                muscleCmd.Parameters.AddWithValue("@ExerciseId", exerciseId);
                muscleCmd.Parameters.AddWithValue("@MuscleId", muscleId);
                await muscleCmd.ExecuteNonQueryAsync();
            }

            return (true, null);
        }

        public async Task<List<Exercise>> GetExercisesWithMusclesAsync(string? searchTerm = null)
        {
            var exercisesDictionary = new Dictionary<long, Exercise>();

            try
            {
                if (_dbConnection.State != ConnectionState.Open)
                    await _dbConnection.OpenAsync();

                var sqlBuilder = new System.Text.StringBuilder(@"
SELECT
    e.id              AS ExerciseId,
    e.user_id         AS UserId,
    e.name            AS ExerciseName,
    e.description     AS ExerciseDescription,
    e.is_precoded     AS IsPrecoded,
    m.id              AS MuscleId,
    m.name            AS MuscleName
FROM dbo.Exercises e
LEFT JOIN dbo.Exercise_Muscles em ON e.id = em.exercise_id
LEFT JOIN dbo.Muscles m ON em.muscle_id = m.id");

                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    sqlBuilder.Append(" WHERE (LOWER(e.name) LIKE @searchTerm OR LOWER(e.description) LIKE @searchTerm)");
                    parameters.Add(new SqlParameter("@searchTerm", $"%{searchTerm.ToLower()}%"));
                }

                sqlBuilder.Append(" ORDER BY e.name, m.name;");
                string finalQuery = sqlBuilder.ToString();

                using var cmd = new SqlCommand(finalQuery, _dbConnection);
                if (parameters.Count > 0)
                    cmd.Parameters.AddRange(parameters.ToArray());

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    long exerciseId = reader.GetInt64(reader.GetOrdinal("ExerciseId"));

                    if (!exercisesDictionary.TryGetValue(exerciseId, out Exercise exercise))
                    {
                        var userId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? (long?)null : reader.GetInt64(reader.GetOrdinal("UserId"));
                        var name = reader.GetString(reader.GetOrdinal("ExerciseName"));
                        var description = reader.GetString(reader.GetOrdinal("ExerciseDescription"));
                        var isPrecoded = reader.GetBoolean(reader.GetOrdinal("IsPrecoded"));

                        exercise = new Exercise(name, description, isPrecoded, userId)
                        {
                            Id = exerciseId
                        };

                        exercisesDictionary[exerciseId] = exercise;
                    }

                    if (!reader.IsDBNull(reader.GetOrdinal("MuscleId")))
                    {
                        var muscleId = reader.GetInt64(reader.GetOrdinal("MuscleId"));
                        var muscleName = reader.IsDBNull(reader.GetOrdinal("MuscleName")) ? "Unnamed Muscle" : reader.GetString(reader.GetOrdinal("MuscleName"));

                        var muscle = new Muscle(muscleId, muscleName);

                        if (!exercise.Muscles.Any(m => m.Id == muscle.Id))
                        {
                            exercise.AddMuscle(muscle);
                        }
                    }
                }

                return exercisesDictionary.Values.ToList();
            }
            catch
            {
                throw;
            }
            finally
            {
                if (_dbConnection.State == ConnectionState.Open)
                    await _dbConnection.CloseAsync();
            }
        }


        public async Task<Exercise?> GetExerciseByIdAsync(long exerciseId)
        {
            if (_dbConnection.State != ConnectionState.Open)
                await _dbConnection.OpenAsync();

            Exercise? exercise = null;

            var sql = @"
SELECT
    e.Id AS ExerciseId,
    e.Name,
    e.Description,
    e.Is_Precoded,
    e.User_Id,
    m.Id AS MuscleId,
    m.Name AS MuscleName
FROM dbo.Exercises e
LEFT JOIN dbo.Exercise_Muscles em ON e.Id = em.exercise_id
LEFT JOIN dbo.Muscles m ON em.muscle_id = m.Id
WHERE e.Id = @Id";

            using var command = new SqlCommand(sql, _dbConnection);
            command.Parameters.AddWithValue("@Id", exerciseId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                if (exercise == null)
                {
                    var name = reader.GetString(reader.GetOrdinal("Name"));
                    var description = reader.GetString(reader.GetOrdinal("Description"));
                    var isPrecoded = reader.GetBoolean(reader.GetOrdinal("Is_Precoded"));
                    var userId = reader.IsDBNull(reader.GetOrdinal("User_Id")) ? (long?)null : reader.GetInt64(reader.GetOrdinal("User_Id"));

                    exercise = new Exercise(name, description, isPrecoded, userId)
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("ExerciseId"))
                    };
                }

                if (!reader.IsDBNull(reader.GetOrdinal("MuscleId")))
                {
                    var muscleId = reader.GetInt64(reader.GetOrdinal("MuscleId"));
                    var muscleName = reader.IsDBNull(reader.GetOrdinal("MuscleName")) ? "Unnamed Muscle" : reader.GetString(reader.GetOrdinal("MuscleName"));

                    var muscle = new Muscle(muscleId, muscleName);

                    if (!exercise.Muscles.Any(m => m.Id == muscle.Id))
                    {
                        exercise.Muscles.Add(muscle);
                    }
                }
            }

            return exercise;
        }
    }
}
