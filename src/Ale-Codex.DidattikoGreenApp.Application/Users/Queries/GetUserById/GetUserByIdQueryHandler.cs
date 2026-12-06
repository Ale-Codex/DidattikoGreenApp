using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Users.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Users.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Queries.GetUserById
{
    public sealed class GetUserByIdQueryHandler(IUserRepository userRepository): IRequestHandler<GetUserByIdQuery, Result<UserDto>>
    {
        public async Task<Result<UserDto>> Handle(GetUserByIdQuery request,CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user is null)
                return Result.Failure<UserDto>(Error.NotFound("User.NotFound", "The specified user was not found."));

            return Result.Success(user.ToDto());
        }
    }
}
