using Ale_Codex.DidattikoGreen.Domain.Books.Events;
using Ale_Codex.DidattikoGreen.Domain.Books.Value_Objects;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreen.Domain.Books
{
    public class Book : AggregateRoot
    {
        private readonly List<BookReview> _reviews = [];
        public IReadOnlyCollection<BookReview> Reviews => _reviews.AsReadOnly();
        public string Title { get; init; }
        public Guid SellerId { get; init; }
        public ISBN ISBNCode { get; init; }
        public Subject Subject { get; init; }
        public int SchoolYear { get; init; }
        public int PublicationYear { get; init; }
        public Money Price { get; private set; }
        public BookStatus Status { get; private set; }
        public ImageUrl MainPhoto { get; private set; }
        public EnvironmentalImpact Impact { get; init; }
        public bool IsAvailable { get; private set; }
        public bool IsSold { get; private set; }

        public int RatingsNumber => _reviews.Count;
        public double AverageRating => _reviews.Count > 0
            ? _reviews.Average(r => r.Rating)
            : 0.0;

        private Book(string title, Guid sellerId, Subject sbj, ISBN code, int schoolYear, int publYear, Money price, BookStatus bookStatus, ImageUrl mainPhoto, EnvironmentalImpact impact)
        {
            Title = title;
            SellerId = sellerId;
            ISBNCode = code;
            Subject = sbj;
            SchoolYear = schoolYear;
            PublicationYear = publYear;
            Price = price;
            Status = bookStatus;
            MainPhoto = mainPhoto;
            Impact = impact;
            IsAvailable = true;
            IsSold = false;
        }

        private Book() { }

        public static Result<Book> Create(string title, Guid sellerId, Subject sbj, ISBN code, int schoolYear, int publYear, Money price, BookStatus bookStatus, ImageUrl mainPhoto, EnvironmentalImpact impact)
        {
            if (string.IsNullOrWhiteSpace(title))
                return Result.Failure<Book>(new Error("Book.Title", "Title cannot be null or empty.", ErrorType.Validation));

            if (sellerId == Guid.Empty)
                return Result.Failure<Book>(new Error("Book.SellerId", "Seller id cannot be empty.", ErrorType.Validation));

            if (sbj is null)
                return Result.Failure<Book>(new Error("Book.Subject", "Subject cannot be null.", ErrorType.Validation));

            if (code is null)
                return Result.Failure<Book>(new Error("Book.ISBN", "ISBN cannot be null.", ErrorType.Validation));

            if (schoolYear < 1 || schoolYear > 5)
                return Result.Failure<Book>(new Error("Book.SchoolYear", "School year of book must be between 1 and 5.", ErrorType.Validation));

            if (publYear < 2000 || publYear > DateTime.UtcNow.Year)
                return Result.Failure<Book>(new Error("Book.PublicationYear", "Book publication year must be between 2000 and current year.", ErrorType.Validation));

            if (price is null || price.Amount <= 0)
                return Result.Failure<Book>(new Error("Book.Price", "Book price must be greater than zero.", ErrorType.Validation));

            if (mainPhoto is null)
                return Result.Failure<Book>(new Error("Book.Photo", "Book photo cannot be null.", ErrorType.Validation));

            if (impact is null)
                return Result.Failure<Book>(new Error("Book.Impact", "Environmental impact cannot be null.", ErrorType.Validation));

            return Result.Success(new Book(title.Trim(), sellerId, sbj, code, schoolYear, publYear, price, bookStatus, mainPhoto, impact));
        }

        public Result AddReview(BookReview review)
        {
            if (review is null)
                return Result.Failure(new Error("Review.Null", "Review cannot be null.", ErrorType.Validation));

            if (_reviews.Any(c => c.CustomerId == review.CustomerId))
                return Result.Failure(new Error("Review.Duplicate", "This customer has already reviewed this book.", ErrorType.StatusConflict));

            if (SellerId == review.CustomerId)
                return Result.Failure(new Error("Review.SelfReview", "Book seller cannot add self review.", ErrorType.StatusConflict));

            _reviews.Add(review);

            Raise(new ReviewAddedEvent(Id, review));
            return Result.Success();
        }

        public Result RemoveReview(Guid customerId)
        {
            var existingReview = _reviews.FirstOrDefault(c => c.CustomerId == customerId);

            if (existingReview is null)
                return Result.Failure(new Error("Review.NotFound", "No review found for this customer on this book.", ErrorType.NotFound));

            _reviews.Remove(existingReview);

            Raise(new ReviewRemovedEvent(Id, existingReview));
            return Result.Success();
        }

        public Result ChangePhoto(Guid requesterCustomerId, ImageUrl imgUrl)
        {
            if (SellerId != requesterCustomerId)
                return Result.Failure(new Error("Book.Photo", "Cannot update photo. You are not the seller.", ErrorType.PermissionDenied));

            if (IsSold)
                return Result.Failure(new Error("Book.Photo", "Cannot update photo of a book that has already been sold.", ErrorType.StatusConflict));

            if (imgUrl is null)
                return Result.Failure(new Error("Book.Photo", "Cannot update to a null photo.", ErrorType.Validation));

            MainPhoto = imgUrl;
            Raise(new PhotoChangedEvent(Id, MainPhoto));
            return Result.Success();
        }

        public Result UpdatePrice(Money price, Guid requesterCustomerId)
        {
            if (SellerId != requesterCustomerId)
                return Result.Failure(new Error("Book.Price", "Cannot update price. You are not the seller.", ErrorType.PermissionDenied));

            if (IsSold)
                return Result.Failure(new Error("Book.Price", "Cannot update price of a book that has already been sold.", ErrorType.StatusConflict));

            if (price is null || price.Amount <= 0)
                return Result.Failure(new Error("Book.Price", "Price must be greater than zero.", ErrorType.Validation));

            if (Price == price)
                return Result.Success();

            var oldPrice = Price;
            Price = price;
            Raise(new PriceUpdatedEvent(Id, oldPrice, Price));
            return Result.Success();
        }

        public Result UpdateStatus(BookStatus status, Guid requesterCustomerId)
        {
            if (SellerId != requesterCustomerId)
                return Result.Failure(new Error("Book.Status", "Cannot update status. You are not the seller.", ErrorType.PermissionDenied));

            if (IsSold)
                return Result.Failure(new Error("Book.Status", "Cannot update status of a book that has already been sold.", ErrorType.StatusConflict));

            if (Status == status)
                return Result.Success();

            var oldStatus = Status;
            Status = status;
            Raise(new StatusUpdatedEvent(Id, oldStatus, Status));
            return Result.Success();
        }

        public Result RemoveFromMarket(Guid requesterCustomerId)
        {
            if (SellerId != requesterCustomerId)
                return Result.Failure(new Error("Book.Remove", "Cannot remove book. You are not the seller.", ErrorType.PermissionDenied));

            if (IsSold)
                return Result.Failure(new Error("Book.Remove", "Cannot remove a book that has already been sold.", ErrorType.StatusConflict));

            if (!IsAvailable)
                return Result.Failure(new Error("Book.Remove", "Book is already removed from market.", ErrorType.StatusConflict));

            IsAvailable = false;
            Raise(new BookRemovedFromMarketEvent(Id));
            return Result.Success();
        }

        public Result RestoreInMarket(Guid requesterCustomerId)
        {
            if (SellerId != requesterCustomerId)
                return Result.Failure(new Error("Book.Restore", "Cannot restore book. You are not the seller.", ErrorType.PermissionDenied));

            if (IsSold)
                return Result.Failure(new Error("Book.Restore", "Cannot restore a book that has already been sold.", ErrorType.StatusConflict));

            if (IsAvailable)
                return Result.Failure(new Error("Book.Restore", "Book is already available in market.", ErrorType.StatusConflict));

            IsAvailable = true;
            Raise(new BookRestoredInMarketEvent(Id));
            return Result.Success();
        }

        public Result MarkAsSold()
        {
            if (IsSold || !IsAvailable)
                return Result.Failure(new Error("Book.Availability", "Book is no longer available.", ErrorType.StatusConflict));

            IsSold = true;
            IsAvailable = false;
            Raise(new BookSoldEvent(Id));
            return Result.Success();
        }

        internal void RestoreAvailability()
        {
            if (!IsSold)
                IsAvailable = true;
        }
    }
}
