using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Carts.Events;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Carts
{
    public class Cart : AggregateRoot
    {
        private readonly List<CartItem> _items = new();
        public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();
        public Guid UserId { get; init; }

        public Money TotalPrice => _items.Aggregate(
            Money.Create(0m).Value,
            (total, item) => total + item.Price);

        public EnvironmentalImpact TotalImpact => _items.Aggregate(
            EnvironmentalImpact.Zero,
            (total, item) => total + item.Impact);

        private Cart() { }
        private Cart(Guid userId) => UserId = userId;

        public static Result<Cart> Create(Guid userId)
        {
            if (userId == Guid.Empty)
                return Result.Failure<Cart>(Error.Validation("UserId", "User id cannot be empty."));

            return Result.Success(new Cart(userId));
        }

        public Result AddItem(Guid bookId, Guid sellerId, string bookTitle, Money price, ImageUrl mainPhoto, EnvironmentalImpact impact)
        {
            if (mainPhoto is null)
                return Result.Failure(Error.Validation("MainPhoto", "Main photo cannot be null."));

            if (sellerId == UserId)
                return Result.Failure(Error.Validation("SelfPurchase", "You cannot add your own book to the cart."));

            if (_items.Any(i => i.BookId == bookId))
                return Result.Failure(new Error("DuplicateBook", "This book is already in your cart.", ErrorType.StatusConflict));

            var itemResult = CartItem.Create(bookId, sellerId, bookTitle, price, mainPhoto, impact);
            if (itemResult.IsFailure)
                return Result.Failure(itemResult.Error);

            _items.Add(itemResult.Value);
            Raise(new BookAddedToCartEvent(UserId, Id, bookId));

            return Result.Success();
        }

        public Result RemoveItem(Guid bookId)
        {
            var item = _items.FirstOrDefault(i => i.BookId == bookId);
            if (item is null)
                return Result.Failure(new Error("Book", "Book not found in the shopping cart.", ErrorType.NotFound));

            _items.Remove(item);
            Raise(new BookRemovedFromCartEvent(UserId, Id, bookId));
            return Result.Success();
        }

        public Result ClearCart()
        {
            _items.Clear();
            return Result.Success();
        }
    }
}
