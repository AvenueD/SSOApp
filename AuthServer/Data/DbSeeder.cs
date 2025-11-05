using AuthServer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // --- 1. Seed Roles ---
            string[] roles = { "Admin", "Manager", "Viewer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // --- 2. Seed Applications ---
            var apps = new[]
            {
                new Application { AppKey = "HRApp", Name = "Human Resource Application" },
                new Application { AppKey = "DocApp", Name = "Document Management Application" },
                new Application { AppKey = "FinanceApp", Name = "Finance Application" }
            };

            foreach (var app in apps)
            {
                if (!context.Applications.Any(a => a.AppKey == app.AppKey))
                    context.Applications.Add(app);
            }

            await context.SaveChangesAsync();

            // --- 3. Seed Default Admin User ---
            var adminEmail = "admin@system.local";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "P@ssw0rd!");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // --- 4. Link Admin to All Applications ---
            var allApps = await context.Applications.ToListAsync();
            foreach (var app in allApps)
            {
                if (!context.UserApplications.Any(ua => ua.UserId == adminUser.Id && ua.ApplicationId == app.Id))
                {
                    context.UserApplications.Add(new UserApplication
                    {
                        UserId = adminUser.Id,
                        ApplicationId = app.Id,
                        Role = "Admin"
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
