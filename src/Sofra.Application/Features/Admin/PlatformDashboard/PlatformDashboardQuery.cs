using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Admin.PlatformDashboard;

public record PlatformDashboardQuery : IRequest<Result<AdminDashboardResponse>>;


