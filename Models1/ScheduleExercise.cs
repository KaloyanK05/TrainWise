using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class ScheduleExercise
    {
        public long Id { get; set; }
        public long Schedule_Id { get; set; }
        public long Exercise_Id { get; set; }
        public int sets { get; set; }
    }
}
