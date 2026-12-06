using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreenApp.Application.Users.Dto;

namespace Ale_Codex.DidattikoGreenApp.Application.Users.Mapper
{
    public static class UserMapper
    {
        public static FullNameDto ToDto(this FullName fullName) =>
            new(
                fullName.FirstName,
                fullName.LastName,
                fullName.Value);

        public static AddressDto ToDto(this Address address) =>
            new(
                address.Street,
                address.CivicNumber,
                address.City,
                address.CAP);

        public static UserDto ToDto(this User user) =>
            new(
                user.Id,
                user.FullName.ToDto(),
                user.Email.Value,
                user.Address.ToDto(),
                user.Number.InternationalNumber);
    }
}
