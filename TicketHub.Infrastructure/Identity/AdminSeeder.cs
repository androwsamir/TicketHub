using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using TicketHub.Domain.Constants;

namespace TicketHub.Infrastructure.Identity;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        var email = configuration["Admin:Email"]
            ?? throw new InvalidOperationException("Admin email is missing.");

        var password = configuration["Admin:Password"]
            ?? throw new InvalidOperationException("Admin password is missing.");

        var fullName = configuration["Admin:FullName"]
            ?? throw new InvalidOperationException("Admin full name is missing.");

        var admin = await userManager.FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create Admin: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(
                admin,
                AppRoles.Admin);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Failed to assign Admin role.");
            }
        }
    }
}