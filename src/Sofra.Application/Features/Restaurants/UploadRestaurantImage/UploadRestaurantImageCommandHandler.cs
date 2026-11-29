using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Restaurants.UploadRestaurantImage;

public class UploadRestaurantImageCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IFileStorage fileStorage,
    IUnitOfWork unitOfWork) : IRequestHandler<UploadRestaurantImageCommand, Result<MyRestaurantResponse>>
{
    public async Task<Result<MyRestaurantResponse>> Handle(
        UploadRestaurantImageCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MyRestaurantResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var previousImagePublicId = restaurant.ImagePublicId;

        var stored = await fileStorage.UploadAsync(request.Image, cancellationToken);

        restaurant.SetImage(stored.Url, stored.StorageId);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (previousImagePublicId is not null)
            await fileStorage.DeleteAsync(previousImagePublicId, cancellationToken);

        var response = await restaurants.ProjectToAsync<MyRestaurantResponse>(r => r.Id == restaurant.Id, cancellationToken);

        return response!;
    }
}
