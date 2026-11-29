using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Carts.Dtos;

namespace Sofra.Application.Features.Carts.UpdateCartItem;

public record UpdateCartItemCommand(Guid FoodItemId, int Quantity) : IRequest<Result<CartResponse>>;


