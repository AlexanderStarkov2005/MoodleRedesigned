using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoodleRedesigned.Domain.User;
using MoodleRedesigned.Application.User;
using Microsoft.AspNetCore.Identity;
using MoodleRedesigned.Infrastructure.Repositories;
using MoodleRedesigned.Infrastructure.Seeders;
using Npgsql;

namespace MoodleRedesigned.Infrastructure;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection serviceCollection,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);

        dataSourceBuilder.EnableDynamicJson();

        var dataSource = dataSourceBuilder.Build();

        serviceCollection.AddDbContext<MoodleRedesignedContext>(options =>
            options
                .UseNpgsql(dataSource));


        serviceCollection
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IUserService, IdentityService>()
            .AddScoped<IEmailSender, DevelopmentEmailSender>();
        
        serviceCollection.AddScoped<IRoleSeeder, RoleSeeder>();

        return serviceCollection;
    }
}