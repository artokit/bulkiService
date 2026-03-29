using BulkiService.Application.Auth.Commands.Register;
using BulkiService.Application.Auth.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace Users;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersApplication(this IServiceCollection services)
    {
        RegisterUserTypeAdapter.Register();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly));

        return services;
    }
}
