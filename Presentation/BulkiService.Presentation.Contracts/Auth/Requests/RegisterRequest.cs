using System.ComponentModel.DataAnnotations;
using BulkiService.Application.Auth.Commands.Register;
using Mapster;

namespace Presentation.Contracts.Auth.Requests;

[AdaptTo(typeof(RegisterCommand))]
public class RegisterRequest
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Patronymic { get; set; }
    public string Password { get; set; }
    [EmailAddress] public string Email { get; set; }
}