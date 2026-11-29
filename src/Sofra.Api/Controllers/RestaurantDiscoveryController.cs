using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Discovery.Dtos;
using Sofra.Application.Features.Discovery.GetRestaurantDetails;
using Sofra.Application.Features.Discovery.ListRestaurants;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/restaurants")]
[ApiController]
public class RestaurantDiscoveryController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicRestaurantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListRestaurants(
        [FromQuery] string? search,
        [FromQuery] Guid? categoryId,
        [FromQuery] bool? acceptingOrders,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new ListRestaurantsQuery(
                new PublicRestaurantFilter(
                    search,
                    categoryId,
                    acceptingOrders),
                new PaginationRequest(pageNumber, pageSize)),
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpGet("{restaurantId:guid}")]
    [ProducesResponseType(typeof(PublicRestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRestaurant(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetRestaurantDetailsQuery(restaurantId),
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }
}


