namespace TrainWise.Models
{
    using System;

    public class Muscle
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
        public Muscle()
        { }

        public Muscle(long id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}