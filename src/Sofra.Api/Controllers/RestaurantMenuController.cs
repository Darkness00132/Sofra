using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Application.Features.Menus.GetRestaurantMenu;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/restaurants")]
[ApiController]
public class RestaurantMenuController(IMediator mediator) : ControllerBase
{
    [HttpGet("{restaurantId:guid}/menu")]
    [ProducesResponseType(typeof(RestaurantMenuResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRestaurantMenu(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetRestaurantMenuQuery(restaurantId),
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }
}


