
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using WorkSphere.Web.Models;

namespace WorkSphere.Web.Services
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            var roleManager =
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Create application roles
            string[] roles = { "Admin", "HR", "Viewer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            "Role creation failed: " +
                            string.Join(", ",
                                result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // 2. Create or process Admin
            await CreateUserAsync(
                userManager, configuration, "Admin", "Admin");

            // 3. Update the EXISTING HR1 account
            // Old username/email identifies the existing database account.
            await UpdateExistingHRAsync(
                userManager,
                configuration);

            // 4. Create or process HR2
            await CreateUserAsync(
                userManager, configuration, "HR2", "HR");

            // 5. Create or process Viewer
            await CreateUserAsync(
                userManager, configuration, "Viewer", "Viewer");
        }

        // TEMPORARY METHOD: Update existing HR1 credentials
        private static async Task UpdateExistingHRAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration)
        {
            // Find the existing account using its OLD username.
            var user =
                await userManager.FindByNameAsync("hr1@worksphere.local");

            if (user == null)
            {
                throw new Exception(
                    "Existing HR account was not found. " +
                    "No new HR account was created.");
            }

            string section = "DemoUsers:HR";

            string newEmail =
                configuration[$"{section}:Email"] ?? "";

            string newUserName =
                configuration[$"{section}:UserName"] ?? "";

            string newPassword =
                configuration[$"{section}:Password"] ?? "";

            if (string.IsNullOrWhiteSpace(newEmail) ||
                string.IsNullOrWhiteSpace(newUserName) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                throw new Exception(
                    "HR1 email, username or password is missing in User Secrets.");
            }

            // Update email
            var emailResult =
                await userManager.SetEmailAsync(user, newEmail);

            if (!emailResult.Succeeded)
            {
                throw new Exception(
                    "HR1 email update failed: " +
                    string.Join(", ",
                        emailResult.Errors.Select(e => e.Description)));
            }

            // Update username
            var usernameResult =
                await userManager.SetUserNameAsync(user, newUserName);

            if (!usernameResult.Succeeded)
            {
                throw new Exception(
                    "HR1 username update failed: " +
                    string.Join(", ",
                        usernameResult.Errors.Select(e => e.Description)));
            }

            // Reset password using ASP.NET Core Identity
            var resetToken =
                await userManager.GeneratePasswordResetTokenAsync(user);

            var passwordResult =
                await userManager.ResetPasswordAsync(
                    user,
                    resetToken,
                    newPassword);

            if (!passwordResult.Succeeded)
            {
                throw new Exception(
                    "HR1 password update failed: " +
                    string.Join(", ",
                        passwordResult.Errors.Select(e => e.Description)));
            }

            // Unlock account for testing
            await userManager.SetLockoutEndDateAsync(user, null);
            await userManager.ResetAccessFailedCountAsync(user);
            await userManager.SetLockoutEnabledAsync(user, false);

            // Ensure HR role remains assigned
            if (!await userManager.IsInRoleAsync(user, "HR"))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(user, "HR");

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        "HR role assignment failed: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }

            Console.WriteLine(
                "Existing HR1 credentials updated successfully.");
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            string configSection,
            string assignedRole)
        {
            string section = $"DemoUsers:{configSection}";

            string fullName =
                configuration[$"{section}:FullName"] ?? "";

            string userName =
                configuration[$"{section}:UserName"] ?? "";

            string email =
                configuration[$"{section}:Email"] ?? "";

            string password =
                configuration[$"{section}:Password"] ?? "";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Missing configuration for {configSection}.");
            }

            var user =
                await userManager.FindByNameAsync(userName);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var createResult =
                    await userManager.CreateAsync(user, password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Creation failed for {userName}: " +
                        string.Join(", ",
                            createResult.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, assignedRole))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(user, assignedRole);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Role assignment failed for {userName}: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }

            Console.WriteLine(
                $"User processed: {userName}, Role: {assignedRole}");
        }
    }
}
