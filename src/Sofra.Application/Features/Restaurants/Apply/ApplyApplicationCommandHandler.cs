using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Restaurants.Apply;

public class ApplyApplicationCommandHandler(
    ICurrentUser currentUser,
    IRepository<RestaurantApplication> applications,
    IRepository<Restaurant> restaurants,
    IUnitOfWork unitOfWork) : IRequestHandler<ApplyApplicationCommand, Result<ApplicationResponse>>
{
    public async Task<Result<ApplicationResponse>> Handle(
        ApplyApplicationCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var hasPendingApplication = await applications.ExistsAsync(
            a => a.ApplicantId == userId && a.Status == RestaurantStatus.PendingApproval,
            cancellationToken);

        var ownsRestaurant = await restaurants.ExistsAsync(
            r => r.OwnerId == userId,
            cancellationToken);

        if (hasPendingApplication)
            return Result<ApplicationResponse>.Failure(
                Error.Conflict(
                    "APPLICATION_ALREADY_PENDING",
                    "You already have an application waiting for review."));

        if (ownsRestaurant)
            return Result<ApplicationResponse>.Failure(
                Error.Conflict("RESTAURANT_ALREADY_EXISTS", "You already own a restaurant."));

        var application = RestaurantApplication.Create(
            userId,
            request.RestaurantName,
            request.Address,
            request.Phone,
            request.Description);

        await applications.AddAsync(application, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await applications.ProjectToAsync<ApplicationResponse>(a => a.Id == application.Id, cancellationToken);

        return response!;
    }
}


