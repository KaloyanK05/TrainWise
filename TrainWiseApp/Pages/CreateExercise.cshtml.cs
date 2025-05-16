using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using TrainWise.Helpers;
using TrainWise.Models;

namespace TrainWise.Pages
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class CreateExerciseModel : PageModel
    {
        private readonly SqlConnection _dbConnection;

        [BindProperty]
        public string ExerciseName { get; set; }

        [BindProperty]
        public string ExerciseDescription { get; set; }

        [BindProperty]
        public List<long> SelectedMuscleIds { get; set; } = new();

        public Exercise CreatedExercise { get; set; }
        public long? UserId { get; set; }

        public string ErrorMessage { get; set; }

        public CreateExerciseModel(SqlConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        // List of all muscles fetched from the DB
        public List<Muscle> AllMuscles { get; set; } = new List<Muscle>();

        public async Task OnGetAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst("UserId");
                if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long parsedId))
                {
                    UserId = parsedId;
                }
            }

            if (_dbConnection.State != System.Data.ConnectionState.Open)
                await _dbConnection.OpenAsync();

            var query = "SELECT id, name FROM Muscles ORDER BY name";
            using (SqlCommand cmd = new SqlCommand(query, _dbConnection))
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AllMuscles.Add(new Muscle
                    {
                        Id = reader.GetInt64(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            await LoadAllMusclesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst("UserId");
                if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long parsedId))
                {
                    UserId = parsedId;
                }
                else
                {
                    ErrorMessage = "User ID not found or invalid.";
                    return Page();
                }
            }
            else
            {
                ErrorMessage = "User is not authenticated.";
                return Page();
            }

            if (_dbConnection.State != System.Data.ConnectionState.Open)
                await _dbConnection.OpenAsync();

            string checkQuery = "SELECT COUNT(*) FROM Exercises WHERE name = @ExerciseName OR description = @ExerciseDescription";
            using (SqlCommand checkCmd = new SqlCommand(checkQuery, _dbConnection))
            {
                checkCmd.Parameters.AddWithValue("@ExerciseName", ExerciseName);
                checkCmd.Parameters.AddWithValue("@ExerciseDescription", ExerciseDescription);

                int existingCount = (int)await checkCmd.ExecuteScalarAsync();
                if (existingCount > 0)
                {
                    ErrorMessage = "You already have this exercise.";
                    return Page();
                }
            }

            string insertQuery = @"
                INSERT INTO Exercises (user_id, name, description, is_precoded) 
                VALUES (@UserId, @Name, @Description, @IsPrecoded);
                SELECT CAST(SCOPE_IDENTITY() AS bigint);";

            long newExerciseId;
            using (SqlCommand insertCmd = new SqlCommand(insertQuery, _dbConnection))
            {
                insertCmd.Parameters.AddWithValue("@UserId", UserId);
                insertCmd.Parameters.AddWithValue("@Name", ExerciseName);
                insertCmd.Parameters.AddWithValue("@Description", ExerciseDescription);
                insertCmd.Parameters.AddWithValue("@IsPrecoded", false);

                newExerciseId = (long)await insertCmd.ExecuteScalarAsync();
            }

            // Insert into ExerciseMuscles for each selected muscle
            string insertMuscleQuery = "INSERT INTO Exercise_Muscles (exercise_id, muscle_id) VALUES (@ExerciseId, @MuscleId)";
            foreach (var muscleId in SelectedMuscleIds)
            {
                using (SqlCommand muscleCmd = new SqlCommand(insertMuscleQuery, _dbConnection))
                {
                    muscleCmd.Parameters.AddWithValue("@ExerciseId", newExerciseId);
                    muscleCmd.Parameters.AddWithValue("@MuscleId", muscleId);
                    await muscleCmd.ExecuteNonQueryAsync();
                }
            }



            return RedirectToPage("CreateExercise");
        }

        private async Task LoadAllMusclesAsync()
        {
            AllMuscles.Clear();

            if (_dbConnection.State != System.Data.ConnectionState.Open)
                await _dbConnection.OpenAsync();

            var query = "SELECT id, name FROM Muscles ORDER BY name";
            using (SqlCommand cmd = new SqlCommand(query, _dbConnection))
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    AllMuscles.Add(new Muscle
                    {
                        Id = reader.GetInt64(0),
                        Name = reader.GetString(1)
                    });
                }
            }
        }
    }
}
