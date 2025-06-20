using Interfaces;
using Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TrainWise.Helpers;
using TrainWise.Models;

namespace TrainWise.Pages
{
    [Authorize]
    public class CreateExerciseModel : PageModel
    {
        private readonly IExerciseManager _exerciseManager;
        private readonly IMuscleManager _muscleManager;

        [BindProperty]
        public string ExerciseName { get; set; }

        [BindProperty]
        public string ExerciseDescription { get; set; }

        [BindProperty]
        public List<long> SelectedMuscleIds { get; set; } = new();

        public Exercise CreatedExercise { get; set; }
        public long? UserId { get; set; }

        public string ErrorMessage { get; set; }

        public List<Muscle> AllMuscles { get; set; } = new List<Muscle>();

        public CreateExerciseModel(IExerciseManager exerciseManager, IMuscleManager muscleManager)
        {
            _exerciseManager = exerciseManager;
            _muscleManager = muscleManager;
        }

        public async Task OnGetAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(AppMessages.UserIdClaimType);
                if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long parsedId))
                {
                    UserId = parsedId;
                }
            }

            AllMuscles = await _muscleManager.GetAllMusclesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!User.Identity.IsAuthenticated)
            {
                ErrorMessage = AppMessages.Messages["AuthError"];
                return Page();
            }

            var userIdClaim = User.FindFirst(AppMessages.UserIdClaimType);
            if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out long userId))
            {
                ErrorMessage = AppMessages.Messages["UserIdErrorMessage"];
                return Page();
            }

            var (success, error) = await _exerciseManager.CreateExerciseAsync(
                ExerciseName,
                ExerciseDescription,
                userId,
                SelectedMuscleIds);

            if (!success)
            {
                ErrorMessage = error ?? AppMessages.Messages["CreateExerciseError"];
                return Page();
            }

            return RedirectToPage(AppConstants.Pages["CreateExercise"]);
        }
    }
}
