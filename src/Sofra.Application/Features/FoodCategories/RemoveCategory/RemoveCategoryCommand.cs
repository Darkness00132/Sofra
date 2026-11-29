using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.FoodCategories.RemoveCategory;

public record RemoveCategoryCommand(Guid CategoryId) : IRequest<Result>;


