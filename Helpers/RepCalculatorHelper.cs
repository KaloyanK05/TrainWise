using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public class RepCalculatorHelper  
    {
        public static double CalculateOneRepMax(double weight, int reps)
        {
            if (weight <= 0 || reps <= 0)
                return 0;

            return weight * (1 + (reps / 30.0));
        }
    }
}


