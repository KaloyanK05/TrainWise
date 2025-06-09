namespace TrainWise.Models
{
    using System;
    using System.Collections.Generic;

    public class Exercise
    {
        public long Id { get; set; }

        public long? UserId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsPrecoded { get; set; }

        public List<Muscle> Muscles { get; set; } = new List<Muscle>();

        public Exercise()
        { }
        public Exercise(string name, string description, bool isPrecoded, long? userId = null)
        {
            Name = name;
            Description = description;
            IsPrecoded = isPrecoded;
            UserId = userId;
            Muscles = new List<Muscle>();  
        }

        public void AddMuscle(Muscle muscle)
        {
            Muscles.Add(muscle);
        }
    }
}
