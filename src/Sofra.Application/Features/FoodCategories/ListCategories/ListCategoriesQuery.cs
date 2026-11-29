using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.FoodCategories.Dtos;

namespace Sofra.Application.Features.FoodCategories.ListCategories;

public record ListCategoriesQuery(FoodCategoryFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<FoodCategoryResponse>>>;


