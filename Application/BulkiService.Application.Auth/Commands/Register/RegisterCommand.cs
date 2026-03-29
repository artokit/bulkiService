using BulkiService.Application.Auth.Common;
using FluentResults;
using MediatR;

namespace BulkiService.Application.Auth.Commands.Register;

public record RegisterCommand(
    string Name,
    string Surname,
    string? Patronymic, 
    string Password,
    string Email
) : IRequest<Result<TokensResult>>;