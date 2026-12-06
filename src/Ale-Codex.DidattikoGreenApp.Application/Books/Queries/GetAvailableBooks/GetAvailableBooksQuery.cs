using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Books;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Books.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Queries.GetAvailableBooks
{
    public sealed record GetAvailableBooksQuery(
    string? Title = null,
    int? SchoolYear = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? Subject = null,
    BookStatus? Status = null) : IRequest<Result<IReadOnlyCollection<BookDto>>>;
}
