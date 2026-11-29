namespace Sofra.Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid GetUserId();

    bool IsInRole(string role);
}


