using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Carts.Dtos;

namespace Sofra.Application.Features.Carts.RemoveCartItem;

public record RemoveCartItemCommand(Guid FoodItemId) : IRequest<Result<CartResponse>>;


