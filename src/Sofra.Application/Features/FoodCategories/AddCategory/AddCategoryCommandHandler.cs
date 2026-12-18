using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.FoodCategories.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.FoodCategories.AddCategory;

public class AddCategoryCommandHandler(IFoodCategoryRepository categories, IUnitOfWork unitOfWork) : IRequestHandler<AddCategoryCommand, Result<FoodCategoryResponse>>
{
    public async Task<Result<FoodCategoryResponse>> Handle(
        AddCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedName = request.Name.Trim();

        if (await categories.ExistsAsync(c => c.Name == normalizedName, cancellationToken))
            return Result<FoodCategoryResponse>.Failure(
                Error.Conflict(
                    "CATEGORY_ALREADY_EXISTS",
                    "A food category with this name already exists."));

        var category = FoodCategory.Create(normalizedName, request.Description);

        await categories.AddAsync(category, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await categories.ProjectToAsync<FoodCategoryResponse>(c => c.Id == category.Id, cancellationToken);

        return response!;
    }
}


