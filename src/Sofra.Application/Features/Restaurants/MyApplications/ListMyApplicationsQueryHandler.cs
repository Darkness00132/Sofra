using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.MyApplications;

public class ListMyApplicationsQueryHandler(
    ICurrentUser currentUser,
    IRestaurantApplicationRepository applications)
    : IRequestHandler<ListMyApplicationsQuery, Result<IReadOnlyList<ApplicationResponse>>>
{
    public async Task<Result<IReadOnlyList<ApplicationResponse>>> Handle(
        ListMyApplicationsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var items = await applications.ListForApplicantAsync(userId, cancellationToken);

        return Result<IReadOnlyList<ApplicationResponse>>.Success(items);
    }
}
