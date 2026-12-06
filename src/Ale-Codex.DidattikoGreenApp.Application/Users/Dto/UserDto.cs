using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Dto
{
    public record UserDto(
    Guid Id,
    FullNameDto FullName,
    string Email,
    AddressDto Address,
    string PhoneNumber);
}
