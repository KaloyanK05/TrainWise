using Interfaces;
using MSSQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;
using RepositoryInterfaces;

namespace Managers
{
    public class MuscleManager : IMuscleManager
    {
        private readonly IMuscleRepository _muscleRepository;
        private List<Muscle> muscles = new List<Muscle>();

        public MuscleManager(IMuscleRepository muscleRepository)
        {
            _muscleRepository = muscleRepository;
        }

        public void AddMuscle(Muscle muscle)
        {
            muscles.Add(muscle);
        }

        public async Task<List<Muscle>> GetAllMusclesAsync()
        {
            try
            {
                return await _muscleRepository.GetAllMusclesAsync();
            }
            catch
            {
                return new List<Muscle>(); 
            }
        }
    }
}
