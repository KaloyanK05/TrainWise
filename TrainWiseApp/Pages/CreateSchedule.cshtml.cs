using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TrainWise.Helpers;
using TrainWise.Models;
using Interfaces;
using Models;

namespace TrainWise.Pages
{
    [Authorize]
    public class CreateScheduleModel : PageModel
    {
        private readonly ILogger<CreateScheduleModel> _logger;
        private readonly IScheduleManager _scheduleManager;
        private readonly IMuscleManager _muscleManager;
        private readonly IExerciseMuscleManager _exerciseMuscleManager;
        private readonly IExerciseManager _exerciseManager;

        public List<Exercise> ScheduleExercises { get; private set; } = new();
        [BindProperty(SupportsGet = true)]
        public Schedule Schedule { get; set; }
        public List<ScheduleExercise> SavedExercises { get; set; } = new();
        public List<Exercise> Exercises { get; private set; } = new();
        public List<Muscle> Muscles { get; set; }
        public string ErrorMessage { get; private set; }

        [BindProperty(SupportsGet = true)]
        public long? MuscleId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        [BindProperty]
        public int Sets { get; set; }

        public CreateScheduleModel(ILogger<CreateScheduleModel> logger, IScheduleManager scheduleManager,
            IMuscleManager muscleManager, IExerciseMuscleManager exerciseMuscleManager, IExerciseManager exerciseManager)
        {
            _logger = logger;
            _scheduleManager = scheduleManager;
            _muscleManager = muscleManager;
            _exerciseMuscleManager = exerciseMuscleManager;
            _exerciseManager = exerciseManager;
        }

        public async Task OnGetAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(AppConstants.UserIdClaimType);
                if (userIdClaim != null && long.TryParse(userIdClaim.Value, out long parsedId))
                {
                    // Store userId somewhere if needed
                }
            }

            Muscles = await _muscleManager.GetAllMusclesAsync();
        }  


        public async Task<IActionResult> OnPostCreateScheduleAsync()
        {
            try
            {
                long userId = CookieHelper.GetUserIdFromClaimsPrincipal(User);

                Schedule.UserId = userId;
                Schedule.CreatedAt = DateTime.UtcNow;

                var savedScheduleExercises = HttpContext.Session.Get<List<ScheduleExercise>>(AppConstants.SessionKeys.SavedScheduleExercises)
                                              ?? new List<ScheduleExercise>();

                if (!savedScheduleExercises.Any())
                {
                    ModelState.AddModelError(string.Empty, AppConstants.Messages.NoExercisesSelected);
                    await OnGetAsync();
                    return Page();
                }

                long newScheduleId = await _scheduleManager.CreateScheduleWithExercisesAsync(Schedule, savedScheduleExercises);

                HttpContext.Session.Remove(AppConstants.SessionKeys.ScheduleExercises);
                HttpContext.Session.Remove(AppConstants.SessionKeys.SavedScheduleExercises);

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, AppConstants.Logs.ScheduleCreationError);
                ErrorMessage = AppConstants.Messages.CreateScheduleError;
                await OnGetAsync();
                return RedirectToPage();
            }
        }
    }
}
