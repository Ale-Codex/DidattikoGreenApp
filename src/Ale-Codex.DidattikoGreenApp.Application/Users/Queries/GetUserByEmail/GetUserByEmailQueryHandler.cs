using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Ale_Codex.DidattikoGreenApp.Application.Users.Dto;
using Ale_Codex.DidattikoGreenApp.Application.Users.Mapper;
using MediatR;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Queries.GetUserByEmail
{
    public sealed class GetUserByEmailQueryHandler(IUserRepository userRepository): IRequestHandler<GetUserByEmailQuery, Result<UserDto>>
    {
        public async Task<Result<UserDto>> Handle(GetUserByEmailQuery request,CancellationToken cancellationToken)
        {
            var emailResult = Email.Create(request.Email);
            if (emailResult.IsFailure)
                return Result.Failure<UserDto>(emailResult.Error);

            var user = await userRepository.GetByEmailAsync(emailResult.Value.Value, cancellationToken);
            if (user is null)
                return Result.Failure<UserDto>(Error.NotFound("User.NotFound", "No user found with the provided email."));

            return Result.Success(user.ToDto());
        }
    }
}
