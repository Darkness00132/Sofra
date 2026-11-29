using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Carts.Dtos;

namespace Sofra.Application.Features.Carts.ClearCart;

public record ClearCartCommand : IRequest<Result<CartResponse>>;


