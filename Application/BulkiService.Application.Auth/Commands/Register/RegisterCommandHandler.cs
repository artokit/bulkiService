using BulkiService.Application.Auth.Common;
using BulkiService.Application.Auth.Common.Interfaces;
using BulkiService.Application.Users.Common.Interfaces.Persistence.Repositories;
using BulkiService.Common.Errors;
using BulkiService.Domain.Users.Entities;
using BulkiService.Domain.Users.Errors;
using FluentResults;
using Mapster;
using MediatR;

namespace BulkiService.Application.Auth.Commands.Register;

public class RegisterCommandHandler(
    IUserRepository userRepository,
    ITokenPairGenerator tokenPairGenerator)
    : IRequestHandler<RegisterCommand, Result<TokensResult>>
{
    public async Task<Result<TokensResult>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = request.Adapt<User>();
        var userEmail = await userRepository.GetByEmailAsync(user.Email, cancellationToken);

        if (userEmail is not null)
        {
            return Result.Fail(UserErrors.UserIsExisted.AddMetadataErrorType(ErrorType.Validation));
        }

        var newUser = await userRepository.CreateAsync(user, cancellationToken);
        var (accessToken, refreshToken) = tokenPairGenerator.CreateToken(newUser.Id, newUser.Email);

        return new TokensResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}