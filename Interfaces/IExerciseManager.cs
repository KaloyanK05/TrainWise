using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using TrainWise.Models;

namespace Interfaces
{
    public interface IExerciseManager
    {
        void AddExercise(Exercise exercise);

        Task<(bool Success, string? ErrorMessage)> CreateExerciseAsync(string name, string description, long userId, List<long> muscleIds);

        Task<List<Exercise>> GetExercisesWithMusclesAsync(string? searchTerm = null);

        Task<Exercise?> GetExerciseByIdAsync(long exerciseId);
    }
}
