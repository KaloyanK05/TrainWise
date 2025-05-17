
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using MSSQL;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrainWise.Models;

namespace TrainWise.Pages.Shared
{
    [Authorize]
    public class ExerciseCatalogModel : PageModel
    {
        private readonly ExerciseRepository _exerciseRepo;
        private readonly ILogger<ExerciseCatalogModel> _logger;

        [BindProperty(SupportsGet = true)] 
        public string SearchTerm { get; set; }

        public List<Exercise> Exercises { get; private set; } = new List<Exercise>();
        public string ErrorMessage { get; private set; }

        public ExerciseCatalogModel(ExerciseRepository exerciseRepository, ILogger<ExerciseCatalogModel> logger)
        {
            _exerciseRepo = exerciseRepository;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            try
            {
                Exercises = await _exerciseRepo.GetExercisesWithMusclesAsync(SearchTerm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load exercises.");
                ErrorMessage = "An error occurred while loading exercises.";
            }
        }
    }
}