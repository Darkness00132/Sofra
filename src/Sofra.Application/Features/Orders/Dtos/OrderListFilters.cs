using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Orders.Dtos;

public record MyOrdersFilter(OrderStatus? Status, DateTime? From, DateTime? To);

public record RestaurantOrdersFilter(OrderStatus? Status);

public record AdminOrderListFilter(Guid? RestaurantId, Guid? CustomerId, OrderStatus? Status, DateTime? From, DateTime? To);


