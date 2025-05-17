using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Threading.Tasks;
using TrainWise.Helpers;
using TrainWise.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using MSSQL;

namespace TrainWise.Pages
{
    public class SignupModel : PageModel
    {
        private readonly UserRepository _userRepository;

        public SignupModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        [BindProperty]
        public string ?Username { get; set; }

        [BindProperty]
        public string ?Email { get; set; }

        [BindProperty]
        public string ?Password { get; set; }

        [BindProperty]
        public string ?ConfirmPassword { get; set; }

        public string ?ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match.";
                return Page();
            }

            long? userId = await _userRepository.RegisterUserAsync(Username, Email, Password);

            if (userId == null)
            {
                ErrorMessage = "Username or Email already exists, or registration failed.";
                return Page();
            }

            // Set the cookie using Claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, Username),
        new Claim("UserId", userId.ToString())
    };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            return RedirectToPage("/Home");
        }
    }
}
