using Sofra.Application.Constants;

namespace Sofra.Application.Features.Admin.ListAccounts;

public record AdminAccountResponse(
    Guid Id,
    string Email,
    string? PhoneNumber,
    bool Locked,
    IReadOnlyList<string> Roles);


