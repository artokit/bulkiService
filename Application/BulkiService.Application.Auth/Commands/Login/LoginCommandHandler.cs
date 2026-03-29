using BulkiService.Application.Auth.Common;
using BulkiService.Application.Auth.Common.Interfaces;
using BulkiService.Application.Auth.Services;
using BulkiService.Application.Users.Common.Interfaces.Persistence.Repositories;
using BulkiService.Common.Errors;
using BulkiService.Domain.Users.Errors;
using FluentResults;
using MediatR;

namespace BulkiService.Application.Auth.Commands.Login;

public class LoginCommandHandler(
    IUserRepository userRepository,
    ITokenPairGenerator tokenPairGenerator)
    : IRequestHandler<LoginCommand, Result<TokensResult>>
{
    public async Task<Result<TokensResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || !HashPassword.Verify(request.Password, user.HashedPassword))
        {
            return Result.Fail(UserErrors.IncorrectEmailOrPassword.AddMetadataErrorType(ErrorType.Unauthorized));
        }

        var tokens = tokenPairGenerator.CreateToken(user.Id, user.Email);

        return Result.Ok(new TokensResult
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken
        });
    }
}
