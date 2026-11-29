using Sofra.Application.Common.Interfaces;
using System.Security.Claims;

namespace Sofra.Api.Services;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid GetUserId()
    {
        var value = httpContextAccessor.HttpContext?.User?.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(value, out var userId))
            throw new UnauthorizedAccessException(
                "You must be signed in to perform this operation.");

        return userId;
    }

    public bool IsInRole(string role) =>
        httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
}


