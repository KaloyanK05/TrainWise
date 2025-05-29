using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;

namespace RepositoryInterfaces
{
    public interface IExerciseRepository
    {
        Task<(bool Success, string? ErrorMessage)> CreateExerciseAsync(string name, string description, long userId, List<long> muscleIds);
        Task<List<Exercise>> GetExercisesWithMusclesAsync(string? searchTerm = null);
        Task<Exercise?> GetExerciseByIdAsync(long exerciseId);
    }
}
