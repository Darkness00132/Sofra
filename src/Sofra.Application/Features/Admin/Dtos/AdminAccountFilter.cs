using Sofra.Application.Constants;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Admin.Dtos;

public record AdminAccountFilter(string? Role, string? Search)
{
    public bool IsValidRole() => Role is null || Roles.All.Contains(Role);
}


