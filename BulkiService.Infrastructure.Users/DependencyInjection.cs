using BulkiService.Application.Users.Common.Interfaces.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BulkiService.Infrastructure.Users;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}
