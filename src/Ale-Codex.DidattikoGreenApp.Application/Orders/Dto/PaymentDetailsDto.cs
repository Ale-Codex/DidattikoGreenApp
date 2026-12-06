using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Orders.Dto
{
    public record PaymentDetailsDto(
    string PaymentMethod,
    string Description,
    int GreenTokensUsed);
}
