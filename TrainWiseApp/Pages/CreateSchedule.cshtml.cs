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

namespace TrainWise.Pages
{
    [Authorize]
    public class CreateScheduleModel : PageModel
    {
        private readonly ExerciseRepository _exerciseRepo;
        private readonly ILogger<CreateScheduleModel> _logger;
        private readonly ScheduleRepository _scheduleRepo;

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

        public CreateScheduleModel(ExerciseRepository exerciseRepository, ILogger<CreateScheduleModel> logger, ScheduleRepository scheduleRepo)
        {
            _exerciseRepo = exerciseRepository;
            _logger = logger;
            _scheduleRepo = scheduleRepo;
        }

        // Napravi OnPost ili OnGet za da vzimash uprajnenieto sled kato go selectirash
        public async Task OnGetAsync()
        {
            try
            {
                Muscles = await _exerciseRepo.GetAllMusclesAsync();

                if (MuscleId.HasValue)
                {
                    Exercises = await _exerciseRepo.GetExercisesByMuscleIdAsync(MuscleId.Value, SearchTerm);
                }
                else
                {
                    Exercises = await _exerciseRepo.GetExercisesWithMusclesAsync(SearchTerm);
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
            // Load previous exercises and schedule-exercises from session
            List<Exercise> exercises = HttpContext.Session.Get<List<Exercise>>("ScheduleExercises") ?? new List<Exercise>();
            List<ScheduleExercise> scheduleExercises = HttpContext.Session.Get<List<ScheduleExercise>>("SavedScheduleExercises") ?? new List<ScheduleExercise>();

            // Get the exercise from DB
            Exercise exercise = await _exerciseRepo.GetExerciseByIdAsync(exerciseId);

            if (exercise != null && !exercises.Any(e => e.Id == exerciseId))
            {
                exercises.Add(exercise);

                // Add new ScheduleExercise mapping with sets
                var scheduleExercise = new ScheduleExercise
                {
                    Schedule_Id = 1,
                    Exercise_Id = exercise.Id,
                    Sets = this.Sets
                };

                scheduleExercises.Add(scheduleExercise);

                // Save back to session
                HttpContext.Session.Set("ScheduleExercises", exercises);
                HttpContext.Session.Set("SavedScheduleExercises", scheduleExercises);
            }

            // Update current list
            ScheduleExercises = exercises;
            SavedExercises = scheduleExercises;

            return Page();
        }

        public async Task<IActionResult> OnPostCreateScheduleAsync()
        {
            try
            {
                long userId = CookieHelper.GetUserIdFromClaimsPrincipal(User);

                // Assign the user id and current timestamp to the schedule
                Schedule.User_id = userId;
                Schedule.created_at = DateTime.UtcNow;

                // Get saved ScheduleExercises from session
                var savedScheduleExercises = HttpContext.Session.Get<List<ScheduleExercise>>("SavedScheduleExercises") ?? new List<ScheduleExercise>();

                if (!savedScheduleExercises.Any())
                {
                    ModelState.AddModelError(string.Empty, "Please add at least one exercise before creating a schedule.");
                    await OnGetAsync(); // Reload exercises/muscles for page display
                    return Page();
                }

                long newScheduleId = await _scheduleRepo.CreateScheduleWithExercisesAsync(Schedule, savedScheduleExercises);

                // Optionally clear session now that schedule is created
                HttpContext.Session.Remove("ScheduleExercises");
                HttpContext.Session.Remove("SavedScheduleExercises");

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating schedule.");
                ErrorMessage = "An error occurred while creating the schedule.";
                await OnGetAsync(); 
                return Page();
            }
        }
    }

}