using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Carts.Commands.AddCart
{
    public sealed record AddCartCommand(Guid UserId) : IRequest<Result<Guid>>;
}
