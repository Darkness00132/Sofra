namespace Sofra.Application.Features.Restaurants.Dtos;

public record ApplicationResponse(
    Guid Id,
    string RestaurantName,
    string Address,
    string Phone,
    string Description,
    string Status,
    string? RejectionReason,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    string ApplicantEmail);


