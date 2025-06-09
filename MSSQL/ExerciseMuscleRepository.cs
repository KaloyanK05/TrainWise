using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;
using RepositoryInterfaces;

namespace MSSQL
{
    public class ExerciseMuscleRepository : IExerciseMuscleRepository
    {
        private readonly SqlConnection _dbConnection;

        public ExerciseMuscleRepository(SqlConnection dbConnection)
        {
            _dbConnection = dbConnection;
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
                        var userId = reader.IsDBNull(reader.GetOrdinal("UserId"))
                            ? (long?)null
                            : reader.GetInt64(reader.GetOrdinal("UserId"));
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
                        var muscleIdFromDb = reader.GetInt64(reader.GetOrdinal("MuscleId"));
                        var muscleName = reader.IsDBNull(reader.GetOrdinal("MuscleName"))
                            ? "Unnamed Muscle"
                            : reader.GetString(reader.GetOrdinal("MuscleName"));

                        var muscle = new Muscle(muscleIdFromDb, muscleName);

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
                        var userId = reader.IsDBNull(reader.GetOrdinal("UserId"))
                            ? (long?)null
                            : reader.GetInt64(reader.GetOrdinal("UserId"));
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
                        var muscleIdFromDb = reader.GetInt64(reader.GetOrdinal("MuscleId"));
                        var muscleName = reader.IsDBNull(reader.GetOrdinal("MuscleName"))
                            ? "Unnamed Muscle"
                            : reader.GetString(reader.GetOrdinal("MuscleName"));

                        var muscle = new Muscle(muscleIdFromDb, muscleName);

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
    }
}
