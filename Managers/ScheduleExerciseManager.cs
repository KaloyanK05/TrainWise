using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces;
using Models;

namespace Managers
{
    public class ScheduleExerciseManager : IScheduleExerciseManager
    {
        private List<ScheduleExercise> scheduleExercises = new List<ScheduleExercise>();

        public void AddShceduleExercise(ScheduleExercise scheduleExercise)
        {
            scheduleExercises.Add(scheduleExercise);
        }
    }
}
