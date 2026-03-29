using Microsoft.AspNetCore.Authorization;

namespace Presentation.Api.Controllers.Abstractions;

[Authorize]
public abstract class ApiController : BaseController { }