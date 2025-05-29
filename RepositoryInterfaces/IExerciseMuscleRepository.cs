using System.Collections.Generic;
using System.Threading.Tasks;
using Models;
using TrainWise.Models;

namespace RepositoryInterfaces
{
    public interface IExerciseMuscleRepository
    {
        Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId);
        Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId, string? searchTerm);
    }
}
