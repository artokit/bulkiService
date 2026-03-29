using BulkiService.Application.Auth.Commands.Register;
using BulkiService.Application.Auth.Services;
using BulkiService.Domain.Users.Entities;
using Mapster;

namespace BulkiService.Application.Auth.Mapping;

public static class RegisterUserTypeAdapter
{
    public static void Register()
    {
        TypeAdapterConfig<RegisterCommand, User>.NewConfig()
            .Map(dest => dest.Id, _ => Guid.NewGuid())
            .Map(dest => dest.Email, src => src.Email.Trim().ToLowerInvariant())
            .Map(dest => dest.HashedPassword, src => HashPassword.Hash(src.Password));
    }
}
