using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoodleRedesigned.Domain.User;
using MoodleRedesigned.Infrastructure.Repositories;
using Npgsql;

namespace MoodleRedesigned.Infrastructure;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection serviceCollection,  IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        
        dataSourceBuilder.EnableDynamicJson(); 
    
        var dataSource = dataSourceBuilder.Build();
        
        serviceCollection.AddDbContext<MoodleRedesignedContext>(options =>
            options
                .UseNpgsql(dataSource));
        
        
        serviceCollection
            .AddScoped<IUserRepository, UserRepository>();
        
        return serviceCollection;
    }
}