using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Orders.RestaurantDashboard;

public record RestaurantDashboardQuery : IRequest<Result<OwnerDashboardResponse>>;


