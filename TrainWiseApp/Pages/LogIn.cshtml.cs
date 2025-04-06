using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient; // Use this for ADO.NET database interaction
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using TrainWise.Helpers;

namespace TrainWise.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(ILogger<LoginModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string storedPasswordHash = null;

            using (SqlConnection conn = new SqlConnection())
            {
                await conn.OpenAsync();

                // Query the database to get the user's stored password hash
                string query = "SELECT password_hash FROM Users WHERE username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", Username);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            storedPasswordHash = reader.GetString(0); // Get the password hash
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(storedPasswordHash) || !PasswordHelper.VerifyPassword(Password, storedPasswordHash))
            {
                ErrorMessage = "Invalid username or password.";
                return Page();
            }

            return RedirectToPage("/Home");
        }
    }
}