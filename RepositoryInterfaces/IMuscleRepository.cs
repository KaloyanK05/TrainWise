using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;

namespace RepositoryInterfaces
{
    public interface IMuscleRepository
    {
        Task<List<Muscle>> GetAllMusclesAsync();
    }
}
