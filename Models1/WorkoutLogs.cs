using System;

namespace Models
{
    public class WorkoutLog
    {
        public long Id { get; private set; }
        public long ScheduleExerciseId { get; private set; }
        public DateTime Date { get; private set; }
        public int SetNumber { get; private set; }
        public int Repetitions { get; private set; }
        public double Weight { get; private set; }

        public WorkoutLog(long scheduleExerciseId, DateTime date, int setNumber, int repetitions, double weight)
        {
            ScheduleExerciseId = scheduleExerciseId;
            Date = date;
            SetNumber = setNumber;
            Repetitions = repetitions;
            Weight = weight;
        }

        public void UpdateReps(int newReps)
        {
            Repetitions = newReps;
        }

        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }
    }
}
