using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sofra.Api.Helper;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.FoodCategories.Dtos;
using Sofra.Application.Features.FoodCategories.ListCategories;

namespace Sofra.Api.Controllers;

[Route("api/v{version:apiVersion}/food-categories")]
[ApiController]
public class FoodCategoriesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<FoodCategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListFoodCategories(
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new ListCategoriesQuery(
                new FoodCategoryFilter(search),
                new PaginationRequest(pageNumber, pageSize)),
            cancellationToken);

        if (result.IsFailure)
            return result.Error.ToActionResult(HttpContext);

        return Ok(result.Response);
    }
}


