using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Orders;
using Ale_Codex.DidattikoGreen.Domain.Orders.Events;
using Ale_Codex.DidattikoGreen.Domain.Orders.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Orders
{
    public class OrderTests
    {
        private static OrderItem CreateValidOrderItem(decimal price = 15m, string title = "Fisica 1")
        {
            return OrderItem.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                title,
                Money.Create(price).Value,
                ImageUrl.Create("https://example.com/book.jpg").Value
            ).Value;
        }

        [Fact]
        public void Create_WithValidParameters_ShouldSucceedCalculateTotalAndRaiseEvent()
        {
            var customerId = Guid.NewGuid();
            var payment = PaymentDetails.FromWallet();
            var items = new List<OrderItem>
            {
                CreateValidOrderItem(12.50m, "Analisi 1"),
                CreateValidOrderItem(17.50m, "Geometria")
            };

            var result = Order.Create(customerId, payment, items);

            result.IsSuccess.Should().BeTrue();
            result.Value.CustomerId.Should().Be(customerId);
            result.Value.PaymentDetails.Should().Be(payment);
            result.Value.Status.Should().Be(OrderStatus.Placed);
            result.Value.TotalPrice.Amount.Should().Be(30.00m);
            result.Value.Items.Should().HaveCount(2);
            result.Value.Date.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            result.Value._domainEvents.Should().ContainSingle(e => e is OrderPlacedEvent);
        }

        [Fact]
        public void Create_WithEmptyCustomerId_ShouldFail()
        {
            var items = new List<OrderItem> { CreateValidOrderItem() };

            var result = Order.Create(Guid.Empty, PaymentDetails.FromWallet(), items);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Customer");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullPaymentDetails_ShouldFail()
        {
            var items = new List<OrderItem> { CreateValidOrderItem() };

            var result = Order.Create(Guid.NewGuid(), null!, items);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.PaymentDetails");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithNullItems_ShouldFail()
        {
            var result = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), null!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Items");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithEmptyItemsList_ShouldFail()
        {
            var result = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem>());

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Items");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Confirm_WhenStatusIsPlaced_ShouldTransitionToConfirmedAndRaiseEvent()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;

            var result = order.Confirm();

            result.IsSuccess.Should().BeTrue();
            order.Status.Should().Be(OrderStatus.Confirmed);
            order._domainEvents.Should().ContainSingle(e => e is OrderConfirmedEvent);
        }

        [Fact]
        public void Confirm_WhenNotPlaced_ShouldFailWithStatusConflict()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;
            order.Confirm();

            var result = order.Confirm();

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Confirmation");
            result.Error.Type.Should().Be(ErrorType.StatusConflict);
        }

        [Fact]
        public void MarkAsReceived_WhenConfirmed_ShouldTransitionToReceivedAndRaiseEvent()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;
            order.Confirm();

            var result = order.MarkAsReceived();

            result.IsSuccess.Should().BeTrue();
            order.Status.Should().Be(OrderStatus.Received);
            order._domainEvents.Should().ContainSingle(e => e is OrderReceivedEvent);
        }

        [Fact]
        public void MarkAsReceived_WhenPlaced_ShouldFailWithStatusConflict()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;

            var result = order.MarkAsReceived();

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Received");
            result.Error.Type.Should().Be(ErrorType.StatusConflict);
            order.Status.Should().Be(OrderStatus.Placed);
        }

        [Fact]
        public void CancelOrder_WhenPlacedOrConfirmed_ShouldTransitionToCancelledAndRaiseEvent()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;
            order.Confirm();

            var result = order.CancelOrder();

            result.IsSuccess.Should().BeTrue();
            order.Status.Should().Be(OrderStatus.Cancelled);
            order._domainEvents.Should().ContainSingle(e => e is OrderCanceledEvent);
        }

        [Fact]
        public void CancelOrder_WhenAlreadyCancelled_ShouldFailWithStatusConflict()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;
            order.CancelOrder();

            var result = order.CancelOrder();

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Status");
            result.Error.Type.Should().Be(ErrorType.StatusConflict);
        }

        [Fact]
        public void CancelOrder_WhenAlreadyReceived_ShouldFailWithStatusConflict()
        {
            var order = Order.Create(Guid.NewGuid(), PaymentDetails.FromWallet(), new List<OrderItem> { CreateValidOrderItem() }).Value;
            order.Confirm();
            order.MarkAsReceived();

            var result = order.CancelOrder();

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Order.Status");
            result.Error.Type.Should().Be(ErrorType.StatusConflict);
            order.Status.Should().Be(OrderStatus.Received);
        }
    }
}
