using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Interfaces;
using TrainWise.Models;
using MSSQL;
using RepositoryInterfaces;

namespace Managers
{
    public class ExerciseManager : IExerciseManager
    {
        private readonly IExerciseRepository _exerciseRepository;
        private List<Exercise> exerciseList = new List<Exercise>();

        public ExerciseManager(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public void AddExercise(Exercise exercise)
        {
            exerciseList.Add(exercise);
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateExerciseAsync(string? name, string? description, long userId, List<long>? muscleIds)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Exercise name cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(description))
                return (false, "Exercise description cannot be null or empty.");

            if (muscleIds == null || muscleIds.Count == 0)
                return (false, "At least one muscle must be selected.");

            try
            {
                return await _exerciseRepository.CreateExerciseAsync(name, description, userId, muscleIds);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<List<Exercise>> GetExercisesWithMusclesAsync(string? searchTerm = null)
        {
            try
            {
                return await _exerciseRepository.GetExercisesWithMusclesAsync(searchTerm);
            }
            catch (Exception)
            {
                return new List<Exercise>();
            }
        }

        public async Task<Exercise?> GetExerciseByIdAsync(long exerciseId)
        {
            try
            {
                return await _exerciseRepository.GetExerciseByIdAsync(exerciseId);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
