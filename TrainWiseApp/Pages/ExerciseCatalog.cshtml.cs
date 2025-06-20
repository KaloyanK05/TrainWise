
using Interfaces;
using Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using MSSQL;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrainWise.Helpers;
using TrainWise.Models;

namespace TrainWise.Pages.Shared
{
    [Authorize]
    public class ExerciseCatalogModel : PageModel
    {
        private readonly ILogger<ExerciseCatalogModel> _logger;
        private readonly IExerciseManager _exerciseManager;
        private readonly IMuscleManager _muscleManager;
        private readonly IExerciseMuscleManager _exerciseMuscleManager;

        public List<Exercise> Exercises { get; private set; } = new List<Exercise>();
        public string ErrorMessage { get; private set; }

        [BindProperty(SupportsGet = true)]
        public long? MuscleId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        public List<Muscle> Muscles { get; set; }

        public ExerciseCatalogModel(ILogger<ExerciseCatalogModel> logger, IExerciseManager exerciseManager,
            IMuscleManager muscleManager ,IExerciseMuscleManager exerciseMuscleManager)
        {
            _logger = logger;
            _exerciseManager = exerciseManager;
            _muscleManager = muscleManager;
            _exerciseMuscleManager = exerciseMuscleManager;
        }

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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, AppMessages.Logs["ExerciseLoadError"]);
                ErrorMessage = AppMessages.Messages["LoadExercisesError"];
            }
        }

    }
}