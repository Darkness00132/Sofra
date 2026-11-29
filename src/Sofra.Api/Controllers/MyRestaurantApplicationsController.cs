using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Apply;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Application.Features.Restaurants.MyApplications;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/restaurants")]
[ApiController]
public class MyRestaurantApplicationsController(IMediator mediator) : ControllerBase
{
    [HttpPost("apply")]
    [Authorize]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApplyForRestaurant(
        ApplyApplicationCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpGet("my-applications")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<ApplicationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ListMyApplications(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMyApplicationsQuery(), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }
}


