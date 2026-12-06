using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Books.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Queries.GetBookById
{
    public sealed record GetBookByIdQuery(Guid BookId) : IRequest<Result<BookDto>>;
}
