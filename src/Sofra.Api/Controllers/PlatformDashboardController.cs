using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Constants;
using Sofra.Application.Features.Admin.PlatformDashboard;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/admin/dashboard")]
[ApiController]
[Authorize(Roles = Roles.Administrator)]
public class PlatformDashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(AdminDashboardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPlatformDashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PlatformDashboardQuery(), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }
}


