using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IScheduleManager
    {
        void AddSchedule(Schedule schedule);
        Task<long> CreateScheduleWithExercisesAsync(Schedule schedule, List<ScheduleExercise> scheduleExercises);
    }
}
