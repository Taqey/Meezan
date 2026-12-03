using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Identity;

public static class IdentitySeeder
{
    public const string RoleUser = "User";
    public const string RoleAdmin = "Admin";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            if (db.Database.IsRelational())
            {
                var pending = await db.Database.GetPendingMigrationsAsync();
                if (pending.Any())
                {
                    logger.LogInformation("Skipping IdentitySeeder because {Count} migrations are pending.", pending.Count());
                    return;
                }
            }

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { RoleUser, RoleAdmin })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = config["AdminSeed:Email"];
            var adminPassword = config["AdminSeed:Password"];
            var adminName = config["AdminSeed:FullName"] ?? "مدير منصة ميزان";

            if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
            {
                var existing = await userManager.FindByEmailAsync(adminEmail);
                if (existing is null)
                {
                    var admin = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true,
                        FullName = adminName
                    };
                    var createRes = await userManager.CreateAsync(admin, adminPassword);
                    if (createRes.Succeeded)
                    {
                        await userManager.AddToRolesAsync(admin, new[] { RoleAdmin, RoleUser });
                        logger.LogInformation("Seeded default Admin user: {Email}", adminEmail);
                    }
                    else
                    {
                        logger.LogWarning("Could not seed default Admin user: {Errors}",
                            string.Join("; ", createRes.Errors.Select(e => e.Description)));
                    }
                }
                else if (!await userManager.IsInRoleAsync(existing, RoleAdmin))
                {
                    await userManager.AddToRoleAsync(existing, RoleAdmin);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "IdentitySeeder skipped due to database state.");
        }
    }
}
