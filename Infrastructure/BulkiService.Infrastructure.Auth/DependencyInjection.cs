using BulkiService.Application.Auth.Common.Interfaces;
using BulkiService.Infrastructure.Auth.Options;
using BulkiService.Infrastructure.Auth.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BulkiService.Infrastructure.Auth;

public static class DependencyInjection
{
    public static IServiceCollection AddJwtAuthTokens(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<ITokenPairGenerator, JwtTokenPairGenerator>();
        return services;
    }
}
