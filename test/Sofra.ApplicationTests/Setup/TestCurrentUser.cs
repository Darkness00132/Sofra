using Sofra.Application.Common.Interfaces;

namespace Sofra.ApplicationTests.Setup;

internal sealed class TestCurrentUser(Guid userId) : ICurrentUser
{
    public Guid GetUserId() => userId;

    public bool IsInRole(string role) => false;
}
