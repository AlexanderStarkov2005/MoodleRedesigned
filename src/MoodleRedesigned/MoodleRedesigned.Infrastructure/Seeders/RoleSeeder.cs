using Microsoft.AspNetCore.Identity;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Infrastructure.Seeders;

public class RoleSeeder(RoleManager<AppUserRole> roleManager) : IRoleSeeder
{
    public async Task SeedAsync()
    {
        foreach (var role in new[] { "Admin", "Manager", "User", "Guest" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new AppUserRole(role));
        }
    }
}