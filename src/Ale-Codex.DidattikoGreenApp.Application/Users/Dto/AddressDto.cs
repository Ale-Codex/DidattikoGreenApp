using System;
using System.Collections.Generic;
using System.Text;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Dto
{
    public record AddressDto(
    string Street,
    string CivicNumber,
    string City,
    string Cap);
}
