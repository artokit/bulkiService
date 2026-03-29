using BulkiService.Common.Errors;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers.Abstractions;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected ActionResult Problem(IReadOnlyList<IError> errors)
    {
        return errors.Count is 0 ? Problem() : Problem(errors[0]);
    }

    private ObjectResult Problem(IError error)
    {
        error.Metadata.TryGetValue(ErrorExtensions.MetadataKeyErrorType, out var errorType);
        var statusCode = errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError,
        };

        return Problem(statusCode: statusCode, title: error.Message);
    }
}