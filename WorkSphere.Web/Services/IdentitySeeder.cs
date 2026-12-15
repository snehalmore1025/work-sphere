
using Microsoft.AspNetCore.Identity;
using WorkSphere.Web.Models;

namespace WorkSphere.Web.Services
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "HR", "Viewer" };

            // Create roles only when they do not exist.
            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create role {role}: " +
                            string.Join(", ",
                                result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Process configured initial accounts.
            await CreateUserIfMissingAsync(
                userManager, configuration, "Admin", "Admin");

            await CreateUserIfMissingAsync(
                userManager, configuration, "HR", "HR");

            await CreateUserIfMissingAsync(
                userManager, configuration, "HR2", "HR");

            await CreateUserIfMissingAsync(
                userManager, configuration, "Viewer", "Viewer");
        }

        private static async Task CreateUserIfMissingAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            string sectionName,
            string roleName)
        {
            string section = $"DemoUsers:{sectionName}";

            string fullName =
                configuration[$"{section}:FullName"] ?? "";

            string userName =
                configuration[$"{section}:UserName"] ?? "";

            string email =
                configuration[$"{section}:Email"] ?? "";

            string password =
                configuration[$"{section}:Password"] ?? "";

            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Missing configuration for {sectionName}.");
            }

            var user = await userManager.FindByNameAsync(userName);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    FullName = string.IsNullOrWhiteSpace(fullName)
                        ? userName
                        : fullName,
                    EmailConfirmed = true
                };

                var createResult =
                    await userManager.CreateAsync(user, password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"User creation failed for {userName}: " +
                        string.Join(", ",
                            createResult.Errors.Select(e => e.Description)));
                }
            }

            // Never reset an existing user's password here.
            // Never disable lockout or reset failed login attempts here.

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(user, roleName);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Role assignment failed for {userName}: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}
