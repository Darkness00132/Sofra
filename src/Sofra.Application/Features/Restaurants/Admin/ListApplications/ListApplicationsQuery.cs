using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.Admin.ListApplications;

public record ListApplicationsQuery(ApplicationListFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<ApplicationResponse>>>;


