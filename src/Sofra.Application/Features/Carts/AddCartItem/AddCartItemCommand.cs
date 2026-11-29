using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Carts.Dtos;

namespace Sofra.Application.Features.Carts.AddCartItem;

public record AddCartItemCommand(Guid FoodItemId, int Quantity) : IRequest<Result<CartResponse>>;


