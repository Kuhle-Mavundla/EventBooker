using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace EventBooker.Data
{
    public static class IdentityDataSeeder
    {
        
        public static async Task SeedAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            string[] roles = new[] { Models.Roles.Admin, Models.Roles.User };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        throw new Exception($"Failed to create role '{role}': {string.Join(", ", roleResult.Errors)}");
                    }
                }
            }

            const string adminEmail = "admin@example.com";
            const string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createUserResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (!createUserResult.Succeeded)
                {
                    throw new Exception($"Failed to create admin user: {string.Join(", ", createUserResult.Errors)}");
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, Models.Roles.Admin))
            {
                var addToRoleResult = await userManager.AddToRoleAsync(adminUser, Models.Roles.Admin);
                if (!addToRoleResult.Succeeded)
                {
                    throw new Exception($"Failed to add admin user to role '{Models.Roles.Admin}': {string.Join(", ", addToRoleResult.Errors)}");
                }
            }
        }
    }
}