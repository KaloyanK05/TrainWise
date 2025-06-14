using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using MSSQL;
using System.ComponentModel;
using RepositoryInterfaces;

namespace Managers
{
    public class ScheduleManager : IScheduleManager
    {
        private readonly IScheduleRepository _scheduleRepository;
        private List<Schedule> schedules = new List<Schedule>();

        public ScheduleManager(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public void AddSchedule(Schedule schedule)
        {
            schedules.Add(schedule);
        }

        public async Task<long> CreateScheduleWithExercisesAsync(Schedule schedule, List<ScheduleExercise> scheduleExercises)
        {
            if (schedule == null) throw new ArgumentNullException(nameof(schedule));
            if (scheduleExercises == null) throw new ArgumentNullException(nameof(scheduleExercises));

            return await _scheduleRepository.CreateScheduleWithExercisesAsync(schedule, scheduleExercises);
        }
    }
}
