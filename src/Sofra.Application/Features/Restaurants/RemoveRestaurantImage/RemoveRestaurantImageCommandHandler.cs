using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Restaurants.RemoveRestaurantImage;

public class RemoveRestaurantImageCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IFileStorage fileStorage,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveRestaurantImageCommand, Result<MyRestaurantResponse>>
{
    public async Task<Result<MyRestaurantResponse>> Handle(
        RemoveRestaurantImageCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MyRestaurantResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        if (restaurant.ImagePublicId is null)
            return Result<MyRestaurantResponse>.Failure(
                Error.BusinessRule("RESTAURANT_IMAGE_NOT_FOUND", "The restaurant has no picture."));

        var removedImagePublicId = restaurant.ImagePublicId;

        restaurant.ClearImage();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await fileStorage.DeleteAsync(removedImagePublicId, cancellationToken);

        var response = await restaurants.ProjectToAsync<MyRestaurantResponse>(r => r.Id == restaurant.Id, cancellationToken);

        return response!;
    }
}
