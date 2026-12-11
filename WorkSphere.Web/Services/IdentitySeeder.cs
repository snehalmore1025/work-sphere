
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

            // Create application roles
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

            // Create users and assign roles
            await CreateUserAsync(
                userManager, configuration, "Admin", "Admin");

            await CreateUserAsync(
                userManager, configuration, "HR", "HR");

            await CreateUserAsync(
                userManager, configuration, "HR2", "HR");

            await CreateUserAsync(
                userManager, configuration, "Viewer", "Viewer");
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
