using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Users.Dto;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Queries.GetUserByEmail
{
    public sealed record GetUserByEmailQuery(string Email) : IRequest<Result<UserDto>>;
}
