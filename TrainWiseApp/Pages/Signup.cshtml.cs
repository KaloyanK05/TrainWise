using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Threading.Tasks;
using TrainWise.Helpers;
using TrainWise.Models;
using Microsoft.Data.SqlClient;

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

            // Check if the user already exists
            using (SqlConnection conn = new SqlConnection())
            {
                await conn.OpenAsync();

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

                // Hash the password
                string hashedPassword = PasswordHelper.HashPassword(Password);

                // Insert new user
                string insertQuery = "INSERT INTO Users (username, email, password_hash, created_at) VALUES (@Username, @Email, @Password, GETDATE())";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@Username", Username);
                    insertCmd.Parameters.AddWithValue("@Email", Email);
                    insertCmd.Parameters.AddWithValue("@Password", hashedPassword);

                    await insertCmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToPage("/Home");
        }
    }
}
