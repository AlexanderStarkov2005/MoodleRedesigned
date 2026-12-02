using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MoodleRedesigned.Infrastructure.Seeders;

public static class SeedersConfiguration
{
    public static async Task Seed(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
            
        var dbContext = services.GetRequiredService<MoodleRedesignedContext>();
        await dbContext.Database.MigrateAsync();
            
        var roleSeeder = services.GetRequiredService<IRoleSeeder>();
        await roleSeeder.SeedAsync();
    }
}