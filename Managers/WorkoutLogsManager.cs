using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using Interfaces;

namespace Managers
{
    public class WorkoutLogsManager : IWorkoutLogsManager
    {
        private List<WorkoutLogs> workoutLogs = new List<WorkoutLogs>();

        public void AddWorkoutLogs(WorkoutLogs workoutLogs)
        {
            this.workoutLogs.Add(workoutLogs);
        }
    }
}
