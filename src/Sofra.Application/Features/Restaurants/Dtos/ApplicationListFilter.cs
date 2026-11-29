using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Restaurants.Dtos;

public record ApplicationListFilter(
    RestaurantStatus? Status,
    string? Search);


