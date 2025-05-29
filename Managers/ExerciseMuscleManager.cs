using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;
using MSSQL;
using Interfaces;
using RepositoryInterfaces;

namespace Managers 
{
    public class ExerciseMuscleManager : IExerciseMuscleManager
    {
        private readonly IExerciseMuscleRepository _exerciseMuscleRepository;
        private List<ExerciseMuscle> exerciseMuscles = new List<ExerciseMuscle>();

        public ExerciseMuscleManager(IExerciseMuscleRepository repository)
        {
            _exerciseMuscleRepository = repository;
        }

        public void AddExerciseMuscle(ExerciseMuscle exerciseMuscle)
        {
            exerciseMuscles.Add(exerciseMuscle);
        }

        public async Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId)
        {
            try
            {
                return await _exerciseMuscleRepository.GetExercisesByMuscleIdAsync(muscleId);
            }
            catch
            {
                return new List<Exercise>();
            }
        }

        public async Task<List<Exercise>> GetExercisesByMuscleIdAsync(long muscleId, string? searchTerm)
        {
            try
            {
                return await _exerciseMuscleRepository.GetExercisesByMuscleIdAsync(muscleId, searchTerm);
            }
            catch
            {
                return new List<Exercise>();
            }
        }
    }
}
