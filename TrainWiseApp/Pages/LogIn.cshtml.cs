using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;
using TrainWise.Helpers;
using TrainWise.Models;
using MSSQL;

namespace TrainWise.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserRepository _userRepository;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(UserRepository userRepository, ILogger<LoginModel> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Home");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var (userId, passwordValid) = await _userRepository.ValidateUserAsync(Username, Password);

                if (!passwordValid || userId == 0)
                {
                    ErrorMessage = "Invalid username or password.";
                    return Page();
                }

                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Username),
                new Claim("UserId", userId.ToString())
            };

                var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");

                await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(claimsIdentity));

                return RedirectToPage("/Home");
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error during login for user {Username}", Username);
                ErrorMessage = "An error occurred during login. Please try again later.";
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for user {Username}", Username);
                ErrorMessage = "An unexpected error occurred. Please try again later.";
                return Page();
            }
        }
    }
}