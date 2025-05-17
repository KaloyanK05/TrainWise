using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TrainWise.Helpers;
using Helpers;

namespace TrainWise.Pages
{
    public class RepCalculatorModel : PageModel
    {
        [BindProperty]
        public double Weight { get; set; }

        [BindProperty]
        public int Reps { get; set; }

        public double OneRepMax { get; private set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            OneRepMax = RepCalculatorHelper.CalculateOneRepMax(Weight, Reps);
        }
    }
}
