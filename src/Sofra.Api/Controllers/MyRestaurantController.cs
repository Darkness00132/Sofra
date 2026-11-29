using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Application.Features.Restaurants.GetMyRestaurant;
using Sofra.Application.Features.Restaurants.RemoveRestaurantImage;
using Sofra.Application.Features.Restaurants.SetAcceptingOrders;
using Sofra.Application.Features.Restaurants.UpdateMyRestaurant;
using Sofra.Application.Features.Restaurants.UploadRestaurantImage;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/restaurants/me")]
[ApiController]
[Authorize]
public class MyRestaurantController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(MyRestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyRestaurant(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMyRestaurantQuery(), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPut]
    [ProducesResponseType(typeof(MyRestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateMyRestaurant(
        UpdateMyRestaurantCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPatch]
    [ProducesResponseType(typeof(MyRestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetAcceptingOrders(
        SetAcceptingOrdersCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPost("image")]
    [ProducesResponseType(typeof(MyRestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadRestaurantImage(
        [FromForm] UploadRestaurantImageForm form,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UploadRestaurantImageCommand(form.Image.ToFileDto()),
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpDelete("image")]
    [ProducesResponseType(typeof(MyRestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveRestaurantImage(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RemoveRestaurantImageCommand(), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    public record UploadRestaurantImageForm(IFormFile Image);
}


