using Microsoft.Extensions.DependencyInjection;
using MoodleRedesigned.Application.User;

namespace MoodleRedesigned.Application;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddScoped<IAccessTokenGenerator, AccessTokenGenerator>()
            .AddScoped<IUserService, UserService>();
        
        return serviceCollection;
    }
}