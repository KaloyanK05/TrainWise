namespace TrainWise.Models
{
    public class Exercise
    {
        public long Id { get; set; }

        public long? User_Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Is_Precoded { get; set; }

        public List<Muscle> Muscles { get; set; } = new List<Muscle>();
    }
}
