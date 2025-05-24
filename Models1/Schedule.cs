using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainWise.Models;

namespace Models
{
    public class Schedule
    {
        public long Id {  get; set; }
        public long User_id { get; set; }
        public string Name { get; set; }

        public DateTime created_at { get; set; }

        public List<Exercise> Exercises { get; set; }

        public Schedule()
        {

        }

        public Schedule(long userId, string name, DateTime createdat, List<Exercise> exercises)
        {
            User_id = userId;
            Name = name;
            created_at = createdat;
            Exercises = exercises;
        }
    }
}
