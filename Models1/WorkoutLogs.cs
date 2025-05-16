using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class WorkoutLogs
    {
        public long Id { get; set; } 
        public long Schedule_Exercise_Id { get; set; }
        public DateTime Date { get; set; }
        public int Set_Number { get; set; }
        public int Reps { get; set; }
        public double Weights { get; set; }
    }
}
