using FluentValidation;
using Sofra.Application.Common.Pagination;

namespace Sofra.Application.Features.Orders.ListRestaurantOrders;

public sealed class ListRestaurantOrdersQueryValidator
    : AbstractValidator<ListRestaurantOrdersQuery>
{
    public ListRestaurantOrdersQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Filter).NotNull().WithMessage("Filter is required.");

        RuleFor(x => x.Pagination).NotNull().SetValidator(new PaginationRequestValidator());
    }
}


