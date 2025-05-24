using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using TrainWise.Models;
using System.Data.Common;

namespace MSSQL
{
    public class ExerciseRepository
    {
        private readonly SqlConnection _dbConnection;

        public ExerciseRepository(SqlConnection dbConnection)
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
                        exercise = new Exercise
                        {
                            Id = exerciseId,
                            User_Id = reader.IsDBNull(reader.GetOrdinal("UserId")) ? (long?)null : reader.GetInt64(reader.GetOrdinal("UserId")),
                            Name = reader.GetString(reader.GetOrdinal("ExerciseName")),
                            Description = reader.GetString(reader.GetOrdinal("ExerciseDescription")),
                            Is_Precoded = reader.GetBoolean(reader.GetOrdinal("IsPrecoded")),
                            Muscles = new List<Muscle>()
                        };
                        exercisesDictionary[exerciseId] = exercise;
                    }

                    if (!reader.IsDBNull(reader.GetOrdinal("MuscleId")))
                    {
                        var muscle = new Muscle
                        {
                            Id = reader.GetInt64(reader.GetOrdinal("MuscleId")),
                            Name = reader.IsDBNull(reader.GetOrdinal("MuscleName")) ? "Unnamed Muscle" : reader.GetString(reader.GetOrdinal("MuscleName"))
                        };

                        if (!exercise.Muscles.Any(m => m.Id == muscle.Id))
                        {
                            exercise.Muscles.Add(muscle);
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
                // Optionally close the connection only if you opened it in this method.
                if (_dbConnection.State == ConnectionState.Open)
                    await _dbConnection.CloseAsync();
            }
        }

        public async Task<Exercise?> GetExerciseByIdAsync(long exerciseId)
        {
            if (_dbConnection.State != ConnectionState.Open)
                await _dbConnection.OpenAsync();

            var query = "SELECT Id, Name, Description FROM Exercises WHERE Id = @Id";
            using var command = new SqlCommand(query, _dbConnection);
            command.Parameters.AddWithValue("@Id", exerciseId);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Exercise
                {
                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                };
            }

            return null;
        }



        public async Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId)
        {
            var exercisesDictionary = new Dictionary<long, Exercise>();

            try
            {
                if (_dbConnection.State != ConnectionState.Open)
                    await _dbConnection.OpenAsync();

                var sql = @"
SELECT
    e.id              AS ExerciseId,
    e.user_id         AS UserId,
    e.name            AS ExerciseName,
    e.description     AS ExerciseDescription,
    e.is_precoded     AS IsPrecoded,
    m.id              AS MuscleId,
    m.name            AS MuscleName
FROM dbo.Exercises e
INNER JOIN dbo.Exercise_Muscles em ON e.id = em.exercise_id
INNER JOIN dbo.Muscles m ON em.muscle_id = m.id
WHERE e.id IN (
    SELECT exercise_id FROM dbo.Exercise_Muscles WHERE muscle_id = @muscleId
)
ORDER BY e.name, m.name;";

                using var cmd = new SqlCommand(sql, _dbConnection);
                cmd.Parameters.AddWithValue("@muscleId", muscleId);

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    long exerciseId = reader.GetInt64(reader.GetOrdinal("ExerciseId"));

                    if (!exercisesDictionary.TryGetValue(exerciseId, out Exercise exercise))
                    {
                        exercise = new Exercise
                        {
                            Id = exerciseId,
                            User_Id = reader.IsDBNull(reader.GetOrdinal("UserId")) ? (long?)null : reader.GetInt64(reader.GetOrdinal("UserId")),
                            Name = reader.GetString(reader.GetOrdinal("ExerciseName")),
                            Description = reader.GetString(reader.GetOrdinal("ExerciseDescription")),
                            Is_Precoded = reader.GetBoolean(reader.GetOrdinal("IsPrecoded")),
                            Muscles = new List<Muscle>()
                        };
                        exercisesDictionary[exerciseId] = exercise;
                    }

                    if (!reader.IsDBNull(reader.GetOrdinal("MuscleId")))
                    {
                        var muscle = new Muscle
                        {
                            Id = reader.GetInt64(reader.GetOrdinal("MuscleId")),
                            Name = reader.IsDBNull(reader.GetOrdinal("MuscleName")) ? "Unnamed Muscle" : reader.GetString(reader.GetOrdinal("MuscleName"))
                        };

                        if (!exercise.Muscles.Any(m => m.Id == muscle.Id))
                        {
                            exercise.Muscles.Add(muscle);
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


        public async Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId, string? searchTerm)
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
INNER JOIN dbo.Exercise_Muscles em ON e.id = em.exercise_id
INNER JOIN dbo.Muscles m ON em.muscle_id = m.id
WHERE e.id IN (
    SELECT exercise_id FROM dbo.Exercise_Muscles WHERE muscle_id = @muscleId
)");

                var parameters = new List<SqlParameter>
        {
            new SqlParameter("@muscleId", muscleId)
        };

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    sqlBuilder.Append(" AND (LOWER(e.name) LIKE @searchTerm OR LOWER(e.description) LIKE @searchTerm)");
                    parameters.Add(new SqlParameter("@searchTerm", $"%{searchTerm.ToLower()}%"));
                }

                sqlBuilder.Append(" ORDER BY e.name, m.name;");
                var finalQuery = sqlBuilder.ToString();

                using var cmd = new SqlCommand(finalQuery, _dbConnection);
                cmd.Parameters.AddRange(parameters.ToArray());

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    long exerciseId = reader.GetInt64(reader.GetOrdinal("ExerciseId"));

                    if (!exercisesDictionary.TryGetValue(exerciseId, out Exercise exercise))
                    {
                        exercise = new Exercise
                        {
                            Id = exerciseId,
                            User_Id = reader.IsDBNull(reader.GetOrdinal("UserId")) ? (long?)null : reader.GetInt64(reader.GetOrdinal("UserId")),
                            Name = reader.GetString(reader.GetOrdinal("ExerciseName")),
                            Description = reader.GetString(reader.GetOrdinal("ExerciseDescription")),
                            Is_Precoded = reader.GetBoolean(reader.GetOrdinal("IsPrecoded")),
                            Muscles = new List<Muscle>()
                        };
                        exercisesDictionary[exerciseId] = exercise;
                    }

                    if (!reader.IsDBNull(reader.GetOrdinal("MuscleId")))
                    {
                        var muscle = new Muscle
                        {
                            Id = reader.GetInt64(reader.GetOrdinal("MuscleId")),
                            Name = reader.IsDBNull(reader.GetOrdinal("MuscleName")) ? "Unnamed Muscle" : reader.GetString(reader.GetOrdinal("MuscleName"))
                        };

                        if (!exercise.Muscles.Any(m => m.Id == muscle.Id))
                        {
                            exercise.Muscles.Add(muscle);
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
    }
}
