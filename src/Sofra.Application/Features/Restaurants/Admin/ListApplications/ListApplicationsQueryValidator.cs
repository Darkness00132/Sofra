using FluentValidation;
using Sofra.Application.Common.Pagination;

namespace Sofra.Application.Features.Restaurants.Admin.ListApplications;

public sealed class ListApplicationsQueryValidator : AbstractValidator<ListApplicationsQuery>
{
    public ListApplicationsQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Filter).NotNull().WithMessage("Filter is required.");

        RuleFor(x => x.Pagination).NotNull().SetValidator(new PaginationRequestValidator());
    }
}


