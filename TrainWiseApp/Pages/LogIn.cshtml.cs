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
using Interfaces;

namespace TrainWise.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ILogger<LoginModel> _logger;
        private readonly IUserManager _userManager;

        public LoginModel(ILogger<LoginModel> logger, IUserManager userManager)
        {
            _logger = logger;
            _userManager = userManager;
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
                return RedirectToPage(AppConstants.Pages.Home);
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
                var (userId, passwordValid) = await _userManager.ValidateUserAsync(Username, Password);

                if (!passwordValid || userId == 0)
                {
                    ErrorMessage = AppConstants.Messages.InvalidLogin;
                    return Page();
                }

                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Username),
                new Claim(AppConstants.UserIdClaimType, userId.ToString())
            };

                var claimsIdentity = new ClaimsIdentity(claims, AppConstants.Auth.CookieScheme);

                await HttpContext.SignInAsync(AppConstants.Auth.CookieScheme, new ClaimsPrincipal(claimsIdentity));
                return RedirectToPage(AppConstants.Pages.Home); 
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error during login for user {Username}", Username);
                ErrorMessage = AppConstants.Messages.LoginDatabaseError;
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for user {Username}", Username);
                ErrorMessage = AppConstants.Messages.LoginUnexpectedError;
                return Page();
            }
        }
    }
}