using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Wallets;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Wallets.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Wallets.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Wallets.Queries.GetWalletByUserId
{
    public sealed class GetWalletByUserIdQueryHandler(IWalletRepository walletRepository): IRequestHandler<GetWalletByUserIdQuery, Result<WalletDto>>
    {
        public async Task<Result<WalletDto>> Handle(GetWalletByUserIdQuery request,CancellationToken cancellationToken)
        {
            var wallet = await walletRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            if (wallet is null)
                return Result.Failure<WalletDto>(Error.NotFound("Wallet.NotFound", "Wallet not found for the specified user."));

            return Result.Success(wallet.ToDto());
        }
    }
}
