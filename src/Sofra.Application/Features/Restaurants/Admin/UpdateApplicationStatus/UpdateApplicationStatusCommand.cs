using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Restaurants.Admin.UpdateApplicationStatus;

public record UpdateApplicationStatusCommand(
    Guid ApplicationId,
    RestaurantStatus Status,
    string? Reason) : IRequest<Result<ApplicationResponse>>;


