using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Carts
{
    public class CartItem : Entity
    {
        public Guid BookId { get; private set; }
        public Guid SellerId { get; private set; }
        public string BookTitle { get; private set; }
        public Money Price { get; init; }
        public ImageUrl MainPhoto { get; init; }
        public EnvironmentalImpact Impact { get; init; }

        private CartItem() { }

        private CartItem(Guid bookId, Guid sellerId, string title, Money price, ImageUrl mainPhoto, EnvironmentalImpact impact)
        {
            BookId = bookId;
            SellerId = sellerId;
            BookTitle = title;
            Price = price;
            MainPhoto = mainPhoto;
            Impact = impact;
        }

        public static Result<CartItem> Create(Guid bookId, Guid sellerId, string title, Money price, ImageUrl mainPhoto, EnvironmentalImpact impact)
        {
            if (bookId == Guid.Empty)
                return Result.Failure<CartItem>(Error.Validation("CartItem.BookId", "Book id cannot be empty."));

            if (sellerId == Guid.Empty)
                return Result.Failure<CartItem>(Error.Validation("CartItem.SellerId", "Seller id cannot be empty."));

            if (string.IsNullOrWhiteSpace(title))
                return Result.Failure<CartItem>(Error.Validation("CartItem.Title", "Book title cannot be empty."));

            if (price is null || price.Amount <= 0)
                return Result.Failure<CartItem>(Error.Validation("CartItem.Price", "Price must be greater than zero."));

            if (mainPhoto is null)
                return Result.Failure<CartItem>(Error.Validation("CartItem.MainPhoto", "Main photo cannot be null."));

            if (impact is null)
                return Result.Failure<CartItem>(Error.Validation("CartItem.Impact", "Environmental impact cannot be null."));

            return Result.Success(new CartItem(bookId, sellerId, title.Trim(), price, mainPhoto, impact));
        }
    }
}
