namespace TrainWise.Models
{
    using System;

    public class Muscle
    {
        public long Id { get; set; }
        public string Name { get; private set; }
        private readonly List<Exercise> _exercises = new();

        public IReadOnlyCollection<Exercise> Exercises => _exercises.AsReadOnly();

        public Muscle(long id, string name)
        {
            Id = id;
            Name = name;
        }

        internal void AddExercise(Exercise exercise)
        {
            _exercises.Add(exercise);
        }

        internal void RemoveExercise(Exercise exercise)
        {
            _exercises.Remove(exercise);
        }
    }
}