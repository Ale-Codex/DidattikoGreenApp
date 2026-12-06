using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders.Events;
using Ale_Codex.DidattikoGreen.Domain.Orders.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Orders
{
    public class Order : AggregateRoot
    {
        public Guid CustomerId { get; init; }
        public DateTime Date { get; init; }
        public PaymentDetails PaymentDetails { get; init; }
        public Money TotalPrice { get; init; }
        public OrderStatus Status { get; private set; }

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        private Order() { }

        private Order(Guid customerId, PaymentDetails paymentDetails, List<OrderItem> items)
        {
            CustomerId = customerId;
            Date = DateTime.UtcNow;
            PaymentDetails = paymentDetails;
            _items = items;
            TotalPrice = CalculateTotalPrice(items);
            Status = OrderStatus.Placed;
        }

        public static Result<Order> Create(Guid customerId, PaymentDetails paymentDetails, List<OrderItem> items)
        {
            if (customerId == Guid.Empty)
                return Result.Failure<Order>(new Error("Order.Customer", "Customer ID cannot be empty", ErrorType.Validation));

            if (paymentDetails is null)
                return Result.Failure<Order>(new Error("Order.PaymentDetails", "Payment details cannot be null", ErrorType.Validation));

            if (items is null || items.Count == 0)
                return Result.Failure<Order>(new Error("Order.Items", "OrderItems must contain at least one item", ErrorType.Validation));

            var order = new Order(customerId, paymentDetails, items);
            order.Raise(new OrderPlacedEvent(order.Id));

            return Result.Success(order);
        }

        public Result Confirm()
        {
            if (Status != OrderStatus.Placed)
                return Result.Failure(new Error("Order.Confirmation", "The order is not in Placed status, cannot confirm", ErrorType.StatusConflict));

            Status = OrderStatus.Confirmed;
            Raise(new OrderConfirmedEvent(Id));

            return Result.Success();
        }

        public Result MarkAsReceived()
        {
            if (Status != OrderStatus.Confirmed)
                return Result.Failure(new Error("Order.Received", "Only confirmed orders can be marked as received", ErrorType.StatusConflict));

            Status = OrderStatus.Received;
            Raise(new OrderReceivedEvent(Id));

            return Result.Success();
        }

        public Result CancelOrder()
        {
            if (Status == OrderStatus.Cancelled)
                return Result.Failure(new Error("Order.Status", "Order is already canceled", ErrorType.StatusConflict));

            if (Status == OrderStatus.Received)
                return Result.Failure(new Error("Order.Status", "Cannot cancel an order that has already been received", ErrorType.StatusConflict));

            Status = OrderStatus.Cancelled;
            Raise(new OrderCanceledEvent(Id));

            return Result.Success();
        }

        private static Money CalculateTotalPrice(List<OrderItem> items) =>
            Money.Create(items.Sum(i => i.Price.Amount)).Value;
    }
}
