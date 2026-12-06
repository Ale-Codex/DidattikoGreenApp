using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Users;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Users
{
    public class UserTests
    {
        private static FullName ValidName() => FullName.Create("Mario", "Rossi").Value;
        private static Email ValidEmail() => Email.Create("mario.rossi@example.com").Value;
        private static Address ValidAddress() => Address.Create("Via Roma", "10", "Milano", "20100").Value;
        private static PhoneNumber ValidPhone() => PhoneNumber.Create("3331234567").Value;

        [Fact]
        public void Create_WithValidParameters_ShouldSucceed()
        {
            var name = ValidName();
            var email = ValidEmail();
            var address = ValidAddress();
            var phone = ValidPhone();

            var result = User.Create(name, email, address, phone, "hashed_password_123");

            result.IsSuccess.Should().BeTrue();
            result.Value.Id.Should().NotBe(Guid.Empty);
            result.Value.FullName.Should().Be(name);
            result.Value.Email.Should().Be(email);
            result.Value.Address.Should().Be(address);
            result.Value.Number.Should().Be(phone);
            result.Value.PasswordHash.Should().Be("hashed_password_123");
        }

        [Fact]
        public void Create_WithSpecificId_ShouldAssignGivenId()
        {
            var id = Guid.NewGuid();

            var result = User.Create(id, ValidName(), ValidEmail(), ValidAddress(), ValidPhone(), "hashed_password_123");

            result.IsSuccess.Should().BeTrue();
            result.Value.Id.Should().Be(id);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Create_WithInvalidPasswordHash_ShouldFail(string? invalidHash)
        {
            var result = User.Create(ValidName(), ValidEmail(), ValidAddress(), ValidPhone(), invalidHash!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("Password Hash");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Change_WithPartialParameters_ShouldUpdateOnlyProvidedFields()
        {
            var user = User.Create(ValidName(), ValidEmail(), ValidAddress(), ValidPhone(), "hash_1").Value;
            var newEmail = Email.Create("nuovo@example.com").Value;
            var newPhone = PhoneNumber.Create("3409876543").Value;

            var result = user.Change(email: newEmail, number: newPhone);

            result.IsSuccess.Should().BeTrue();
            user.Email.Should().Be(newEmail);
            user.Number.Should().Be(newPhone);
            user.FullName.FirstName.Should().Be("Mario");
            user.Address.City.Should().Be("Milano");
        }

        [Fact]
        public void ChangePassword_WithValidHash_ShouldUpdatePasswordHash()
        {
            var user = User.Create(ValidName(), ValidEmail(), ValidAddress(), ValidPhone(), "old_hash").Value;

            var result = user.ChangePassword("new_secure_hash");

            result.IsSuccess.Should().BeTrue();
            user.PasswordHash.Should().Be("new_secure_hash");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ChangePassword_WithInvalidHash_ShouldFail(string? invalidHash)
        {
            var user = User.Create(ValidName(), ValidEmail(), ValidAddress(), ValidPhone(), "old_hash").Value;

            var result = user.ChangePassword(invalidHash!);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("New password");
            result.Error.Type.Should().Be(ErrorType.Validation);
            user.PasswordHash.Should().Be("old_hash");
        }
    }
}
