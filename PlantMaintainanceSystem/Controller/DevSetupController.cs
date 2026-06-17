using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApplication.Model;

namespace TestApplication.Controller
{
    /// <summary>
    /// DEVELOPMENT ONLY — Remove this controller before deploying to production.
    /// Visit /DevSetup/ResetPasswords once to set all seed user passwords to known values.
    /// </summary>
    [AllowAnonymous]
    public class DevSetupController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext  _db;
        private readonly PasswordHasher<User>  _hasher;

        public DevSetupController(ApplicationDbContext db)
        {
            _db     = db;
            _hasher = new PasswordHasher<User>();
        }

        /// <summary>
        /// GET /DevSetup/ResetPasswords
        /// Resets all three seed accounts to known passwords using the app's own PasswordHasher.
        /// Safe to call multiple times.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ResetPasswords()
        {
            // Define seed accounts: username → plaintext password
            var accounts = new[]
            {
                new { Username = "admin",    Password = "Admin@123"    },
                new { Username = "reporter", Password = "Reporter@123" },
                new { Username = "engineer", Password = "Engineer@123" }
            };

            int updated = 0;
            string report = "<h2>PITS – Password Reset (Dev Only)</h2><table border='1' cellpadding='8'>" +
                            "<tr><th>Username</th><th>Role</th><th>Result</th></tr>";

            foreach (var account in accounts)
            {
                User user = await _db.Users.FirstOrDefaultAsync(u => u.Username == account.Username);
                if (user == null)
                {
                    report += $"<tr><td>{account.Username}</td><td>—</td><td style='color:red'>NOT FOUND in DB</td></tr>";
                    continue;
                }

                // Update password using the exact same PasswordHasher the login uses
                user.Password = _hasher.HashPassword(user, account.Password);

                // Ensure engineer has the correct role for the Dashboard
                if (account.Username == "engineer" && user.Role == RoleNames.Assignee)
                {
                    user.Role = RoleNames.Engineer;
                }

                user.IsActive = true;
                _db.Users.Update(user);
                updated++;

                report += $"<tr><td>{account.Username}</td><td>{user.Role}</td>" +
                          $"<td style='color:green'>✓ Password set to <strong>{account.Password}</strong></td></tr>";
            }

            await _db.SaveChangesAsync();

            report += "</table>" +
                      $"<p><strong>{updated} account(s) updated.</strong></p>" +
                      "<hr/><p style='color:grey;font-size:.85em'>" +
                      "⚠️ Remove <code>DevSetupController.cs</code> before deploying to production.</p>" +
                      "<p><a href='/Account/Login'>→ Go to Login</a></p>";

            return Content(report, "text/html");
        }
    }
}
