using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Books.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Books.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Queries.GetBookById
{
    public sealed class GetBookByIdQueryHandler(IBookRepository bookRepository): IRequestHandler<GetBookByIdQuery, Result<BookDto>>
    {
        public async Task<Result<BookDto>> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await bookRepository.GetByIdAsync(request.BookId, cancellationToken);
            if (book is null)
                return Result.Failure<BookDto>(Error.NotFound("Book.NotFound", "The specified book was not found."));

            return Result.Success(book.ToDto());
        }
    }
}
