using System;
using System.Collections.Generic;
using TrainWise.Models;

namespace Models
{
    public class Schedule
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string Name { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<Exercise> Exercises { get; set; } = new List<Exercise>();

        public Schedule()
        {
        }

        public Schedule(long id, string name, long userId)
        {
            Id = id;
            Name = name;
            UserId = userId;
        }

        public Schedule(long userId, string name, DateTime createdAt, List<Exercise> exercises)
        {
            UserId = userId;
            Name = name;
            CreatedAt = createdAt;
            Exercises = new List<Exercise>(exercises);
        }
        public void AddExercise(Exercise exercise)
        {
             Exercises.Add(exercise);
        }

        public void RemoveExercise(Exercise exercise)
        {
            Exercises.Remove(exercise);
        }
    }
}
