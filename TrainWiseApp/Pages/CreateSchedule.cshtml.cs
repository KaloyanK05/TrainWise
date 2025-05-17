using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainWise.Pages
{
    [Authorize]
    public class CreateScheduleModel : PageModel
    {
        [BindProperty]
        public ScheduleInputModel Input { get; set; } = new ScheduleInputModel();

        // Inject services if needed (e.g., for fetching exercises)
        // private readonly IExerciseService _exerciseService;
        // public CreateScheduleModel(IExerciseService exerciseService) { _exerciseService = exerciseService; }

        public void OnGet()
        {
            // Pre-load anything if necessary
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Server-side check to remove items potentially marked for removal by JS if needed
            // Input.Exercises.RemoveAll(e => e.IsMarkedForRemoval); // If using a flag

            if (!ModelState.IsValid)
            {
                // Re-populate necessary data if needed for dropdowns/search
                // Example: ViewData["Exercises"] = await _exerciseService.GetAllAsync();
                return Page(); // Return page to show validation errors
            }

            // --- Process Valid Data ---
            // The Input.Exercises list should now be populated with ExerciseId and Sets
            // Save the Schedule (Input.Name, Input.Description)
            // Save the associated exercises (from Input.Exercises list)

            // Example:
            System.Diagnostics.Debug.WriteLine($"Creating Schedule: {Input.Name}");
            foreach (var exercise in Input.Exercises)
            {
                System.Diagnostics.Debug.WriteLine($"- Exercise ID: {exercise.ExerciseId}, Sets: {exercise.Sets}");
                // Map exercise.ExerciseId and exercise.Sets to your database entities
            }

            // Save to database...

            TempData["SuccessMessage"] = "Schedule created successfully!";
            return RedirectToPage("./Index"); // Or appropriate success page
        }
    }

    // Input model for the main schedule details
    public class ScheduleInputModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        // List to hold the exercises added to the schedule
        // Add [ValidateNever] if you handle validation entirely client-side or within OnPost
        [Required(ErrorMessage = "Please add at least one exercise to the schedule.")]
        [MinLength(1, ErrorMessage = "Please add at least one exercise to the schedule.")]
        public List<ScheduleExerciseInput> Exercises { get; set; } = new List<ScheduleExerciseInput>();
    }

    // Input model for each exercise within the schedule list
    public class ScheduleExerciseInput
    {
        // Required hidden field to correlate form elements to this item
        // This ID could be the actual Exercise DB ID or just a temporary unique identifier
        [Required]
        public int ExerciseId { get; set; } // Or string if using names/GUIDs initially

        // You might want ExerciseName to display it if validation fails and page reloads
        public string ExerciseName { get; set; } // This would need to be populated OnGet/OnPost for redisplay

        [Required]
        [Range(1, 100, ErrorMessage = "Sets must be between 1 and 100.")]
        public int Sets { get; set; } = 3; // Default value

        // Optional: Add property for reps, weight, etc.
        // public string Reps { get; set; }
    }
}