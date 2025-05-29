using System.Collections.Generic;
using System.Threading.Tasks;
using TrainWise.Models;

namespace Interfaces
{
    public interface IExerciseMuscleManager
    {
        void AddExerciseMuscle(ExerciseMuscle exerciseMuscle);
        Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId);
        Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId, string? searchTerm);
    }
}
