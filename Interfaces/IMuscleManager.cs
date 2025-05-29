using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;

namespace Interfaces
{
    public interface IMuscleManager
    {
        void AddMuscle(Muscle muscle);
        Task<List<Muscle>> GetAllMusclesAsync();
    }
}
