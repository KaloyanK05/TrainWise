
using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrainWise.Models;

namespace TrainWise.Pages.Shared
{
    public class ExerciseCatalogModel : PageModel
    {
        private readonly SqlConnection _dbConnection;
        private readonly ILogger<ExerciseCatalogModel> _logger;

        [BindProperty(SupportsGet = true)] 
        public string SearchTerm { get; set; }

        public List<Exercise> Exercises { get; private set; } = new List<Exercise>();
        public string ErrorMessage { get; private set; }

        public ExerciseCatalogModel(SqlConnection dbConnection, ILogger<ExerciseCatalogModel> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            var exercisesDictionary = new Dictionary<long, Exercise>();

            try
            {
                if (_dbConnection.State != System.Data.ConnectionState.Open)
                {
                    await _dbConnection.OpenAsync();
                }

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

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                {
                    sqlBuilder.Append(" WHERE (LOWER(e.name) LIKE @searchTerm OR LOWER(e.description) LIKE @searchTerm)");
                    parameters.Add(new SqlParameter("@searchTerm", $"%{SearchTerm.ToLower()}%"));
                }
                // --- End New ---

                // Append ORDER BY clause
                sqlBuilder.Append(" ORDER BY e.name, m.name;");
                string finalQuery = sqlBuilder.ToString();

                using (SqlCommand cmd = new SqlCommand(finalQuery, _dbConnection))
                {
                    if (parameters.Count > 0)
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                    }
                    // --- End New ---

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        int exIdOrdinal = reader.GetOrdinal("ExerciseId");
                        int userIdOrdinal = reader.GetOrdinal("UserId");
                        int exNameOrdinal = reader.GetOrdinal("ExerciseName");
                        int exDescOrdinal = reader.GetOrdinal("ExerciseDescription");
                        int isPrecodedOrdinal = reader.GetOrdinal("IsPrecoded");
                        int muscleIdOrdinal = reader.GetOrdinal("MuscleId");
                        int muscleNameOrdinal = reader.GetOrdinal("MuscleName");

                        while (await reader.ReadAsync())
                        {
                            long currentExerciseId = reader.GetInt64(exIdOrdinal);
                            Exercise exerciseEntry;

                            if (!exercisesDictionary.TryGetValue(currentExerciseId, out exerciseEntry))
                            {
                                exerciseEntry = new Exercise
                                {
                                    Id = currentExerciseId,
                                    User_Id = reader.IsDBNull(userIdOrdinal) ? (long?)null : reader.GetInt64(userIdOrdinal),
                                    Name = reader.GetString(exNameOrdinal),
                                    Description = reader.GetString(exDescOrdinal),
                                    Is_Precoded = reader.GetBoolean(isPrecodedOrdinal),
                                    Muscles = new List<Muscle>()
                                };
                                exercisesDictionary.Add(currentExerciseId, exerciseEntry);
                                Exercises.Add(exerciseEntry);
                            }

                            if (!reader.IsDBNull(muscleIdOrdinal))
                            {
                                var muscle = new Muscle
                                {
                                    Id = reader.GetInt64(muscleIdOrdinal),
                                    Name = reader.IsDBNull(muscleNameOrdinal) ? "Unnamed Muscle" : reader.GetString(muscleNameOrdinal)
                                };
                                if (!exerciseEntry.Muscles.Any(m => m.Id == muscle.Id))
                                {
                                    exerciseEntry.Muscles.Add(muscle);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error fetching exercises with search term '{SearchTerm}'.", SearchTerm);
                ErrorMessage = "Could not load exercises due to a database error.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error fetching exercises with search term '{SearchTerm}'.", SearchTerm);
                ErrorMessage = "An unexpected error occurred while loading exercises.";
            }
        }
    }
}