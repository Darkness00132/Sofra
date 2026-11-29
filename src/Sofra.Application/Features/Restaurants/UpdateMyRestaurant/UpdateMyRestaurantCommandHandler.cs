using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Exceptions;

namespace Sofra.Application.Features.Restaurants.UpdateMyRestaurant;

public class UpdateMyRestaurantCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateMyRestaurantCommand, Result<MyRestaurantResponse>>
{
    public async Task<Result<MyRestaurantResponse>> Handle(
        UpdateMyRestaurantCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MyRestaurantResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        try
        {
            restaurant.UpdateInfo(
                request.Name,
                request.Address,
                request.Phone,
                request.Description);
        }
        catch (DomainException ex)
        {
            return Result<MyRestaurantResponse>.Failure(
                Error.BusinessRule("RESTAURANT_INFO_INVALID", ex.Message));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await restaurants.ProjectToAsync<MyRestaurantResponse>(r => r.Id == restaurant.Id, cancellationToken);

        return response!;
    }
}
