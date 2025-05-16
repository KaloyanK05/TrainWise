using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Threading.Tasks;
using TrainWise.Helpers;
using TrainWise.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace TrainWise.Pages
{
    public class SignupModel : PageModel
    {
       

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string ConfirmPassword { get; set; }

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

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match.";
                return Page();
            }

            using (SqlConnection conn = new SqlConnection(/* your connection string here */))
            {
                await conn.OpenAsync();

                // Check if the user already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE username = @Username OR email = @Email";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", Username);
                    checkCmd.Parameters.AddWithValue("@Email", Email);

                    int existingCount = (int)await checkCmd.ExecuteScalarAsync();
                    if (existingCount > 0)
                    {
                        ErrorMessage = "Username or Email already exists.";
                        return Page();
                    }
                }

                // Hash password
                string hashedPassword = PasswordHelper.HashPassword(Password);

                // Insert user and return the ID
                string insertQuery = @"
            INSERT INTO Users (username, email, password_hash, created_at)
            OUTPUT INSERTED.id
            VALUES (@Username, @Email, @Password, GETDATE())";

                long userId;
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@Username", Username);
                    insertCmd.Parameters.AddWithValue("@Email", Email);
                    insertCmd.Parameters.AddWithValue("@Password", hashedPassword);

                    userId = (long)await insertCmd.ExecuteScalarAsync(); // This retrieves the inserted ID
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
            }

            // Redirect after signup & login
            return RedirectToPage("/Home");
        }
    }
}
