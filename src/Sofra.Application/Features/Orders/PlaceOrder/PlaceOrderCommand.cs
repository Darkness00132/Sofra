using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Orders.PlaceOrder;

public record PlaceOrderCommand(
    FulfilmentType FulfilmentType,
    PaymentMethod PaymentMethod,
    string? DeliveryAddress) : IRequest<Result<PlaceOrderResponse>>;


