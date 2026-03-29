using BulkiService.Application.Auth.Common;
using FluentResults;
using MediatR;

namespace BulkiService.Application.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<Result<TokensResult>>;