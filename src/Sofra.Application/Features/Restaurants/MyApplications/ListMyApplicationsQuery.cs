using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.MyApplications;

public record ListMyApplicationsQuery : IRequest<Result<IReadOnlyList<ApplicationResponse>>>;


