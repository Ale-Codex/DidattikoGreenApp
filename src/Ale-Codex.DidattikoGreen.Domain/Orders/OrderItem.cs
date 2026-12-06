using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;

namespace Ale_Codex.DidattikoGreen.Domain.Orders
{
    public class OrderItem : Entity
    {
        public Guid BookId { get; init; }
        public Guid SellerId { get; init; }
        public string BookTitle { get; private set; }
        public Money Price { get; init; }
        public ImageUrl MainPhoto { get; init; }

        private OrderItem() { }

        private OrderItem(Guid bookId, Guid sellerId, string bookTitle, Money price, ImageUrl mainPhoto)
        {
            BookId = bookId;
            SellerId = sellerId;
            BookTitle = bookTitle;
            Price = price;
            MainPhoto = mainPhoto;
        }

        public static Result<OrderItem> Create(Guid bookId, Guid sellerId, string bookTitle, Money price, ImageUrl mainPhoto)
        {
            if (bookId == Guid.Empty)
                return Result.Failure<OrderItem>(new Error("BookId", "Book ID cannot be empty", ErrorType.Validation));

            if (sellerId == Guid.Empty)
                return Result.Failure<OrderItem>(new Error("SellerId", "Seller ID cannot be empty", ErrorType.Validation));

            if (string.IsNullOrWhiteSpace(bookTitle))
                return Result.Failure<OrderItem>(new Error("BookTitle", "Title cannot be null or whitespace", ErrorType.Validation));

            if (price is null || price.Amount <= 0)
                return Result.Failure<OrderItem>(new Error("BookPrice", "Price must be greater than zero", ErrorType.Validation));

            if (mainPhoto is null)
                return Result.Failure<OrderItem>(new Error("MainPhoto", "Book photo cannot be null", ErrorType.Validation));

            return Result.Success(new OrderItem(bookId, sellerId, bookTitle, price, mainPhoto));
        }
    }
}
