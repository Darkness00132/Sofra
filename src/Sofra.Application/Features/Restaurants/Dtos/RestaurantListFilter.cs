using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Restaurants.Dtos;

public record RestaurantListFilter(
    RestaurantStatus? Status,
    string? Search);


