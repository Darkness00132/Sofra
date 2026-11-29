using FluentValidation;
using Sofra.Application.Common.Pagination;

namespace Sofra.Application.Features.Admin.ListAccounts;

public sealed class ListAccountsQueryValidator : AbstractValidator<ListAccountsQuery>
{
    public ListAccountsQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Filter).NotNull().WithMessage("Filter is required.");

        RuleFor(x => x.Pagination).NotNull().SetValidator(new PaginationRequestValidator());

        RuleFor(x => x.Filter)
            .Must(f => f.IsValidRole())
            .WithMessage("Role filter must be Customer, Restaurant or Administrator.");
    }
}


