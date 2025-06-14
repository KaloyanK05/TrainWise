using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TrainWise.Pages
{
    [Authorize]
    public class ViewScheduleModel : PageModel
    {
        public List<Exercise> Exercises { get; set; }

        public void OnGet()
        {
            Exercises = LoadExercisesFromDatabase(); 
        }

        [BindProperty]
        public List<List<string>> ScheduleData { get; set; }

        public IActionResult OnPostSave([FromBody] TrainingSubmission data)
        {
            // Save the schedule (data.Schedule) into the database
            // Associate it with user/date/etc.
            return new JsonResult(new { success = true });
        }

        private List<Exercise> LoadExercisesFromDatabase()
        {
            // Example mockup
            return new List<Exercise>
        {
            new Exercise { Name = "Bench Press" },
            new Exercise { Name = "Pull Ups" },
            new Exercise { Name = "Squats" }
        };
        }

        public class Exercise
        {
            public string Name { get; set; }
        }

        public class TrainingSubmission
        {
            public List<List<string>> Schedule { get; set; }
        }
    }
}
