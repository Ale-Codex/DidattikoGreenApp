using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Wallets.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Wallets.Queries.GetWalletByUserId
{
    public sealed record GetWalletByUserIdQuery(Guid UserId) : IRequest<Result<WalletDto>>;
}
