using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;
using TrainWise.Helpers;

namespace TrainWise.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ILogger<LoginModel> _logger;
        private readonly SqlConnection _dbConnection;

        public LoginModel(ILogger<LoginModel> logger, SqlConnection dbConnection)
        {
            _logger = logger;
            _dbConnection = dbConnection;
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
                // User already logged in, redirect to Home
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

            string storedPasswordHash = null;

            try
            {
                if (_dbConnection.State != System.Data.ConnectionState.Open)
                {
                    await _dbConnection.OpenAsync();
                }

                string query = "SELECT password_hash FROM Users WHERE username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, _dbConnection))
                {
                    cmd.Parameters.AddWithValue("@Username", Username);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            storedPasswordHash = reader.GetString(0);
                        }
                    }
                }

                if (string.IsNullOrEmpty(storedPasswordHash) || !PasswordHelper.VerifyPassword(Password, storedPasswordHash))
                {
                    ErrorMessage = "Invalid username or password.";
                    return Page();
                }

                // **Sign in the user**
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, Username),
            // You can add roles or other claims here if you want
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