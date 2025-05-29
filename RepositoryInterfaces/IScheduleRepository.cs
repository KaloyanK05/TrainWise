using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryInterfaces
{
    public interface IScheduleRepository
    {
        Task<long> CreateScheduleWithExercisesAsync(Schedule schedule, List<ScheduleExercise> scheduleExercises);
    }
}
