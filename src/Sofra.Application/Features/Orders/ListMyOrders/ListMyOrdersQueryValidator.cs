using FluentValidation;
using Sofra.Application.Common.Pagination;

namespace Sofra.Application.Features.Orders.ListMyOrders;

public sealed class ListMyOrdersQueryValidator : AbstractValidator<ListMyOrdersQuery>
{
    public ListMyOrdersQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Filter).NotNull().WithMessage("Filter is required.");

        RuleFor(x => x.Pagination).NotNull().SetValidator(new PaginationRequestValidator());

        RuleFor(x => x.Filter)
            .Must(f => f.From is null || f.To is null || f.From <= f.To)
            .WithMessage("From date must be before the To date.");
    }
}


