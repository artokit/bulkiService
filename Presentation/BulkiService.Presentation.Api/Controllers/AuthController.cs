using BulkiService.Application.Auth.Commands.Login;
using BulkiService.Application.Auth.Commands.Register;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Controllers.Abstractions;
using Presentation.Contracts.Auth.Requests;

namespace Presentation.Api.Controllers;


[Route("auth")]
public class AuthController(IMediator mediator) : BaseController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = request.Adapt<RegisterCommand>();
        var result = await mediator.Send(command);
        
        if (!result.IsFailed)
        {
            return Ok(result.Value);
        }

        return Problem(result.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = request.Adapt<LoginCommand>();
        var result = await mediator.Send(command);

        if (!result.IsFailed)
        {
            return Ok(result.Value);
        }

        return Problem(result.Errors);
    }
}