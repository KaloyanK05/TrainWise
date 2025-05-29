using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MSSQL;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TrainWise.Models;
using TrainWise.Pages.Shared;
using TrainWise.Helpers;
using Models;
using Interfaces;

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


        public List<Exercise> ScheduleExercises { get; private set; } = new List<Exercise>();
        [BindProperty (SupportsGet = true)]
        public Schedule Schedule { get; set; }
        public List<ScheduleExercise> SavedExercises { get; set; } = new List<ScheduleExercise>();

        public List<Exercise> Exercises { get; private set; } = new List<Exercise>();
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

        // Napravi OnPost ili OnGet za da vzimash uprajnenieto sled kato go selectirash
        public async Task OnGetAsync()
        {
            try
            {
                Muscles = await _muscleManager.GetAllMusclesAsync();

                if (MuscleId.HasValue)
                {
                    Exercises = await _exerciseMuscleManager.GetExercisesByMuscleIdAsync(MuscleId.Value, SearchTerm);
                }
                else
                {
                    Exercises = await _exerciseManager.GetExercisesWithMusclesAsync(SearchTerm);
                }
                ScheduleExercises = HttpContext.Session.Get<List<Exercise>>("ScheduleExercises") ?? new List<Exercise>();
               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load exercises.");
                    ErrorMessage = "An error occurred while loading exercises.";
            }
        }

        public async Task<IActionResult> OnPostAddExerciseAsync(long exerciseId)
        {
            List<Exercise> exercises = HttpContext.Session.Get<List<Exercise>>("ScheduleExercises") ?? new List<Exercise>();
            List<ScheduleExercise> scheduleExercises = HttpContext.Session.Get<List<ScheduleExercise>>("SavedScheduleExercises") ?? new List<ScheduleExercise>();

            Exercise exercise = await _exerciseManager.GetExerciseByIdAsync(exerciseId);

            if (exercise != null && !exercises.Any(e => e.Id == exerciseId))
            {
                exercises.Add(exercise);

                var scheduleExercise = new ScheduleExercise
                {
                    Schedule_Id = 1,
                    Exercise_Id = exercise.Id,
                    Sets = this.Sets
                };

                scheduleExercises.Add(scheduleExercise);

                HttpContext.Session.Set("ScheduleExercises", exercises);
                HttpContext.Session.Set("SavedScheduleExercises", scheduleExercises);
            }

            ScheduleExercises = exercises;
            SavedExercises = scheduleExercises;

            await OnGetAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostCreateScheduleAsync()
        {
            try
            {
                long userId = CookieHelper.GetUserIdFromClaimsPrincipal(User);

                Schedule.User_id = userId;
                Schedule.created_at = DateTime.UtcNow;

                var savedScheduleExercises = HttpContext.Session.Get<List<ScheduleExercise>>("SavedScheduleExercises") ?? new List<ScheduleExercise>();

                if (!savedScheduleExercises.Any())
                {
                    ModelState.AddModelError(string.Empty, "Please add at least one exercise before creating a schedule.");
                    await OnGetAsync(); 
                    return Page();
                }

                long newScheduleId = await _scheduleManager.CreateScheduleWithExercisesAsync(Schedule, savedScheduleExercises);

                HttpContext.Session.Remove("ScheduleExercises");
                HttpContext.Session.Remove("SavedScheduleExercises");

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating schedule.");
                ErrorMessage = "An error occurred while creating the schedule.";
                await OnGetAsync();
                return RedirectToPage();
            }
        }
    }

}