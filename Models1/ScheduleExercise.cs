using System;

namespace Models
{
    public class ScheduleExercise
    {
        public long Id { get; set; }
        public long ScheduleId { get; set; }
        public long ExerciseId { get; set; }
        public int Sets { get; set; }
        public List<WorkoutLog> WorkoutLogs { get; set; }

        public ScheduleExercise() { }

        public ScheduleExercise(long exerciseId, int sets)
        {
            ExerciseId = exerciseId;
            Sets = sets;
        }

        public ScheduleExercise(long scheduleId, long exerciseId, int sets)
        {
            ScheduleId = scheduleId;
            ExerciseId = exerciseId;
            Sets = sets;
        }
    }
}
