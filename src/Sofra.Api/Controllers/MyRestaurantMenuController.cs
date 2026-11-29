using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Api.Services;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.AddMenuItem;
using Sofra.Application.Features.Menus.AddMenuType;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Application.Features.Menus.GetMyMenu;
using Sofra.Application.Features.Menus.RemoveMenuItem;
using Sofra.Application.Features.Menus.RemoveMenuItemImage;
using Sofra.Application.Features.Menus.RemoveMenuType;
using Sofra.Application.Features.Menus.SetMenuItemAvailability;
using Sofra.Application.Features.Menus.UpdateMenuItem;
using Sofra.Application.Features.Menus.UpdateMenuType;
using Sofra.Application.Features.Menus.UploadMenuItemImage;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/restaurants/me/menu")]
[ApiController]
[Authorize]
public class MyRestaurantMenuController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(MyMenuResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyMenu(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMyMenuQuery(), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPost("types")]
    [ProducesResponseType(typeof(MenuTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddMenuType(
        AddMenuTypeCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPut("types/{menuTypeId:guid}")]
    [ProducesResponseType(typeof(MenuTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateMenuType(
        Guid menuTypeId,
        UpdateMenuTypeCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            command with
            {
                MenuTypeId = menuTypeId,
            },
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpDelete("types/{menuTypeId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveMenuType(
        Guid menuTypeId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RemoveMenuTypeCommand(menuTypeId), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok();
    }

    [HttpPost("items")]
    [ProducesResponseType(typeof(MenuItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddMenuItem(
        AddMenuItemCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPut("items/{foodItemId:guid}")]
    [ProducesResponseType(typeof(MenuItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateMenuItem(
        Guid foodItemId,
        UpdateMenuItemCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            command with
            {
                FoodItemId = foodItemId,
            },
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpDelete("items/{foodItemId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveMenuItem(
        Guid foodItemId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RemoveMenuItemCommand(foodItemId), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok();
    }

    [HttpPatch("items/{foodItemId:guid}/availability")]
    [ProducesResponseType(typeof(MenuItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetMenuItemAvailability(
        Guid foodItemId,
        SetMenuItemAvailabilityCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            command with
            {
                FoodItemId = foodItemId,
            },
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpPost("items/{foodItemId:guid}/image")]
    [ProducesResponseType(typeof(MenuItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadMenuItemImage(
        Guid foodItemId,
        [FromForm] UploadMenuItemImageForm form,
        CancellationToken cancellationToken)
    {
        var command = new UploadMenuItemImageCommand(foodItemId, form.Image.ToFileDto());

        var result = await mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    [HttpDelete("items/{foodItemId:guid}/image")]
    [ProducesResponseType(typeof(MenuItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMenuItemImage(
        Guid foodItemId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RemoveMenuItemImageCommand(foodItemId),
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }

    public record UploadMenuItemImageForm(IFormFile Image);
}


