using FluentValidation;
using Sofra.Application.Common.Pagination;

namespace Sofra.Application.Features.Admin.ListPayments;

public sealed class ListPaymentsQueryValidator : AbstractValidator<ListPaymentsQuery>
{
    public ListPaymentsQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Filter).NotNull().WithMessage("Filter is required.");

        RuleFor(x => x.Pagination).NotNull().SetValidator(new PaginationRequestValidator());
    }
}


