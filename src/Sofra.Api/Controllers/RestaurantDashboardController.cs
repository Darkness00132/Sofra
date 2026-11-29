using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.RestaurantDashboard;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/restaurants")]
[ApiController]
[Authorize]
public class RestaurantDashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(OwnerDashboardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRestaurantDashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RestaurantDashboardQuery(), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }
}


