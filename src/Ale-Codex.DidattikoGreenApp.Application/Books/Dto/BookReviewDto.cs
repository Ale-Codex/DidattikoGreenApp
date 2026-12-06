using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Books.Dto
{
    public record BookReviewDto(
    Guid CustomerId,
    string CustomerFullName,
    int Rating,
    DateTime CreatedAt);
}
