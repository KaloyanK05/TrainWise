using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;
using Helpers;
using TrainWise.Helpers;

namespace TrainWise.Pages
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            await HttpContext.SignOutAsync(AppConstants.Auth["CookieScheme"]);
            return RedirectToPage(AppConstants.Pages["Login"]);
        }
    }
}
