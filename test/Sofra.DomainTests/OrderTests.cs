using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class OrderTests
{
    private static readonly Guid CustomerId = Guid.NewGuid();

    private static readonly Guid RestaurantId = Guid.NewGuid();

    private static readonly Guid StaffId = Guid.NewGuid();

    [Fact]
    public void A_new_order_starts_pending_with_zero_totals()
    {
        var order = PickupOrder();

        order.Status.Should().Be(OrderStatus.Pending);
        order.Total.Should().Be(0m);
    }

    [Fact]
    public void A_delivery_order_requires_a_delivery_address()
    {
        Action create = () => DeliveryOrder(deliveryAddress: null);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_delivery_order_starts_with_pending_delivery_tracking()
    {
        var order = DeliveryOrder();

        order.DeliveryStatus.Should().Be(DeliveryStatus.Pending);
    }

    [Fact]
    public void A_pickup_order_does_not_track_delivery()
    {
        var order = PickupOrder();

        order.DeliveryStatus.Should().Be(DeliveryStatus.NotApplicable);
    }

    [Fact]
    public void Items_can_only_be_added_while_the_order_is_pending()
    {
        var order = PickupOrder();
        order.Accept(StaffId);

        Action addItem = () => AddBurger(order);

        addItem.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_item_quantity_must_be_greater_than_zero()
    {
        var order = PickupOrder();

        Action addItem = () => AddBurger(order, quantity: 0);

        addItem.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_item_price_cannot_be_negative()
    {
        var order = PickupOrder();

        Action addItem = () => AddBurger(order, unitPrice: -1m);

        addItem.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_item_can_be_removed_while_the_order_is_pending()
    {
        var order = PickupOrder();
        var item = AddBurger(order);

        order.RemoveItem(item.Id);

        order.OrderItems.Should().BeEmpty();
    }

    [Fact]
    public void Totals_cannot_be_set_on_an_order_without_items()
    {
        var order = PickupOrder();

        Action setTotals = () => order.SetTotals(tax: 0m, deliveryFee: 0m, discount: 0m);

        setTotals.Should().Throw<DomainException>();
    }

    [Fact]
    public void Totals_cannot_contain_negative_values()
    {
        var order = PickupOrder();
        AddBurger(order);

        Action setTotals = () => order.SetTotals(tax: -1m, deliveryFee: 0m, discount: 0m);

        setTotals.Should().Throw<DomainException>();
    }

    [Fact]
    public void The_discount_cannot_exceed_the_order_amount()
    {
        var order = PickupOrder();
        AddBurger(order, quantity: 2);

        Action setTotals = () => order.SetTotals(tax: 0m, deliveryFee: 0m, discount: 150m);

        setTotals.Should().Throw<DomainException>();
    }

    [Fact]
    public void The_order_total_is_subtotal_plus_tax_and_delivery_fee_minus_discount()
    {
        var order = PickupOrder();
        AddBurger(order, quantity: 2);

        order.SetTotals(tax: 5m, deliveryFee: 10m, discount: 10m);

        order.Subtotal.Should().Be(100m);
        order.Total.Should().Be(105m);
    }

    [Fact]
    public void The_subtotal_is_calculated_from_the_order_items()
    {
        var order = PickupOrder();
        AddBurger(order, quantity: 2);

        order.CalculateSubtotal().Should().Be(100m);
    }

    [Fact]
    public void An_order_can_only_be_accepted_while_pending()
    {
        var order = PickupOrder();

        order.Accept(StaffId);

        order.Status.Should().Be(OrderStatus.Accepted);

        Action acceptAgain = () => order.Accept(StaffId);

        acceptAgain.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_can_only_start_preparing_from_accepted()
    {
        var order = PickupOrder();

        Action startPreparing = () => order.StartPreparing(StaffId);

        startPreparing.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_can_only_be_marked_ready_from_preparing()
    {
        var order = PickupOrder();
        order.Accept(StaffId);

        Action markReady = () => order.MarkReady(StaffId);

        markReady.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_can_only_be_completed_from_ready()
    {
        var order = PickupOrder();
        order.Accept(StaffId);

        Action complete = () => order.Complete(StaffId);

        complete.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_order_can_only_be_rejected_while_pending()
    {
        var order = PickupOrder();
        order.Accept(StaffId);

        Action reject = () => order.Reject("Out of stock", StaffId);

        reject.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_pending_order_can_be_cancelled()
    {
        var order = PickupOrder();

        order.Cancel(OrderCancellationReason.CustomerRequested, note: null, changedBy: CustomerId);

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void A_completed_order_cannot_be_cancelled()
    {
        var order = CompletedOrder();

        Action cancel = () =>
            order.Cancel(
                OrderCancellationReason.CustomerRequested,
                note: null,
                changedBy: CustomerId);

        cancel.Should().Throw<DomainException>();
    }

    [Fact]
    public void Completing_an_order_stamps_the_completion_time()
    {
        var order = ReadyOrder();

        order.Complete(StaffId);

        order.Status.Should().Be(OrderStatus.Completed);
        order.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Marking_a_delivery_order_ready_collects_it()
    {
        var order = DeliveryOrder();

        TakeToReady(order);

        order.Status.Should().Be(OrderStatus.Ready);
        order.DeliveryStatus.Should().Be(DeliveryStatus.Collected);
    }

    [Fact]
    public void Completing_a_delivery_order_marks_it_delivered()
    {
        var order = DeliveryOrder();
        TakeToReady(order);

        order.Complete(StaffId);

        order.DeliveryStatus.Should().Be(DeliveryStatus.Delivered);
    }

    [Fact]
    public void Completing_a_pickup_order_leaves_delivery_status_not_applicable()
    {
        var order = ReadyOrder();

        order.Complete(StaffId);

        order.DeliveryStatus.Should().Be(DeliveryStatus.NotApplicable);
    }

    [Fact]
    public void Every_status_change_is_recorded_in_the_order_history()
    {
        var order = PickupOrder();

        // creation itself opens the history with the initial Pending entry
        order.StatusHistory.Should().HaveCount(1);
        order.StatusHistory.Single().Status.Should().Be(OrderStatus.Pending);
        order.StatusHistory.Single().ChangedByUserId.Should().Be(CustomerId);

        order.Accept(StaffId);
        order.StartPreparing(StaffId);

        var history = order.StatusHistory.ToList();

        history.Should().HaveCount(3);
        history[0].Status.Should().Be(OrderStatus.Pending);
        history[1].Status.Should().Be(OrderStatus.Accepted);
        history[2].Status.Should().Be(OrderStatus.Preparing);

        foreach (var entry in history.Skip(1))
            entry.ChangedByUserId.Should().Be(StaffId);
    }

    private static OrderItem AddBurger(Order order, int quantity = 1, decimal unitPrice = 50m) =>
        order.AddItem(Guid.NewGuid(), quantity, unitPrice);

    private static void TakeToReady(Order order)
    {
        order.Accept(StaffId);
        order.StartPreparing(StaffId);
        order.MarkReady(StaffId);
    }

    private static Order PickupOrder() =>
        Order.Create(CustomerId, RestaurantId, FulfilmentType.Pickup, PaymentMethod.CashOnDelivery);

    private static Order DeliveryOrder(string? deliveryAddress = "12 Nile St, Cairo") =>
        Order.Create(
            CustomerId,
            RestaurantId,
            FulfilmentType.Delivery,
            PaymentMethod.CashOnDelivery,
            deliveryAddress);

    private static Order ReadyOrder()
    {
        var order = PickupOrder();

        TakeToReady(order);

        return order;
    }

    private static Order CompletedOrder()
    {
        var order = ReadyOrder();

        order.Complete(StaffId);

        return order;
    }
}
