using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Books.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Books.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Queries.GetAvailableBooks
{
    public sealed class GetAvailableBooksQueryHandler(IBookRepository bookRepository): IRequestHandler<GetAvailableBooksQuery, Result<IReadOnlyCollection<BookDto>>>
    {
        public async Task<Result<IReadOnlyCollection<BookDto>>> Handle(GetAvailableBooksQuery request, CancellationToken cancellationToken)
        {
            var books = await bookRepository.GetByBooksDetailsAsync(
                title: request.Title,
                schoolYear: request.SchoolYear,
                minPrice: request.MinPrice,
                maxPrice: request.MaxPrice,
                status: request.Status,
                subject: request.Subject,
                cancellationToken: cancellationToken);

            IReadOnlyCollection<BookDto> dtos = books
                .Where(b => b.IsAvailable)
                .Select(b => b.ToDto())
                .ToList()
                .AsReadOnly();

            return Result.Success(dtos);
        }
    }
}
