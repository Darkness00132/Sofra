using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Domain.Exceptions;

namespace Sofra.Application.Features.Orders.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IOrderRepository orders,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateOrderStatusCommand, Result<OrderDetailsResponse>>
{
    public async Task<Result<OrderDetailsResponse>> Handle(
        UpdateOrderStatusCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<OrderDetailsResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var order = await orders.FindWithDetailsAsync(request.OrderId, cancellationToken);

        if (order is null || order.RestaurantId != restaurant.Id)
            return Result<OrderDetailsResponse>.Failure(
                Error.NotFound("ORDER_NOT_FOUND", "The order was not found."));

        try
        {
            switch (request.Status)
            {
                case OrderStatus.Accepted:
                    order.Accept(userId);

                    break;

                case OrderStatus.Rejected:
                    order.Reject(request.Reason!, userId);

                    break;

                case OrderStatus.Preparing:
                    order.StartPreparing(userId);

                    break;

                case OrderStatus.Ready:
                    order.MarkReady(userId);

                    break;

                case OrderStatus.Completed:
                    order.Complete(userId);

                    CompleteCashPayment(order);

                    break;

                default:
                    return Result<OrderDetailsResponse>.Failure(
                        Error.Validation(
                            "STATUS_NOT_SUPPORTED",
                            "Status must be Accepted, Rejected, Preparing, Ready or Completed."));
            }
        }
        catch (DomainException ex)
        {
            return Result<OrderDetailsResponse>.Failure(
                Error.BusinessRule("ORDER_STATUS_INVALID", ex.Message));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await orders.GetDetailsAsync(order.Id, cancellationToken);

        return response!;
    }

    private static void CompleteCashPayment(Order order)
    {
        var cashPayment = order.Payments.FirstOrDefault(p =>
            p.PaymentMethod == PaymentMethod.CashOnDelivery && p.Status == PaymentStatus.Pending);

        cashPayment?.MarkCompleted();
    }
}


