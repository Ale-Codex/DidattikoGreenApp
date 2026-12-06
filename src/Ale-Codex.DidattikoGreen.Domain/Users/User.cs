using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.ValueObjects;
using Ale_Codex.DidattikoGreen.SharedKernel;
using Error = Ale_Codex.DidattikoGreen.SharedKernel.Error;

namespace Ale_Codex.DidattikoGreen.Domain.Users
{
    public class User : AggregateRoot
    {
        public FullName FullName { get; private set; }
        public Email Email { get; private set; }
        public Address Address { get; private set; }
        public PhoneNumber Number { get; private set; }
        public string PasswordHash { get; private set; }
        public int GreenTokenAmount { get; private set; }

        private User() { }
        private User(FullName fullName, Email email, Address address, PhoneNumber number, string passwordHash) : base()
        {
            FullName = fullName;
            Email = email;
            Address = address;
            Number = number;
            PasswordHash = passwordHash;
            GreenTokenAmount = 0;
        }
        private User(Guid id, FullName fullName, Email email, Address address, PhoneNumber number, string passwordHash) : base(id)
        {
            FullName = fullName;
            Email = email;
            Address = address;
            Number = number;
            PasswordHash = passwordHash;
            GreenTokenAmount = 0;
        }

        public static Result<User> Create(FullName fullName, Email email, Address address, PhoneNumber number, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result.Failure<User>(Error.Validation("Password Hash", "Hash cannot be null or white spaces"));
            var customer = new User(fullName, email, address, number, passwordHash);

            return Result.Success(customer);
        }

        //For DTOS
        public static Result<User> Create(Guid id, FullName fullName, Email email, Address address, PhoneNumber number, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result.Failure<User>(Error.Validation("Password Hash", "Hash cannot be null or white spaces"));
            var customer = new User(id, fullName, email, address, number, passwordHash);

            return Result.Success(customer);
        }

        public Result Change(FullName? fullName = null, Email? email = null, Address? address = null, PhoneNumber? number = null)
        { 
            FullName = fullName ?? FullName;
            Email = email ?? Email;
            Address = address ?? Address;
            Number = number ?? Number;

            return Result.Success();
        }
        public Result ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
            {
                return Result.Failure(new Error("New password", "New password hash is null or white spaces", ErrorType.Validation));
            }

            PasswordHash = newPasswordHash;
            return Result.Success();
        }
        public Result UseTokens(int amount)
        {
            if (amount <= 0)
                return Result.Failure(Error.Validation("Green tokens", "You need to use potisive amount of tokens"));
            if (amount > GreenTokenAmount)
                return Result.Failure(Error.Validation("Green tokens", "Your green tokens amount isn't enough"));
            GreenTokenAmount -= amount;
            return Result.Success();
        }
        public Result AddTokens(int amount)
        {
            if (amount <= 0)
                return Result.Failure(Error.Validation("Green tokens", "You can be given potisive amount of tokens"));
            if (amount > 10000)
                return Result.Failure(Error.Validation("Green tokens", "Amount of tokens given too high"));
            GreenTokenAmount += amount;
            return Result.Success();
        }
    }
}
