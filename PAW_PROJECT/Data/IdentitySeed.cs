using Microsoft.AspNetCore.Identity;
using PAW_PROJECT.Models;

namespace PAW_PROJECT.Data
{
    public static class IdentitySeed
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Datele adminului vin din configurare (user-secrets sau variabile de mediu), nu din cod
            var adminEmail = configuration["Admin:Email"];
            var adminPassword = configuration["Admin:Password"];
            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword)) return;

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    PozaProfilBase64 = ""
                };

                var createPowerUser = await userManager.CreateAsync(admin, adminPassword);
                if (!createPowerUser.Succeeded)
                {
                    throw new InvalidOperationException("Contul de admin nu a putut fi creat: "
                        + string.Join(" ", createPowerUser.Errors.Select(e => e.Description)));
                }
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}