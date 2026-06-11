using Atm.Application.Contracts.Accounts.Models;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Contracts.Accounts.Operations;

public static class CreateAccount
{
    public sealed record Request(
        Guid SessionKey,
        AccountNumber AccountNumber,
        PinCode PinCode,
        Price InitialBalance);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(AccountDto Account) : Response;

        public sealed record Unauthorized : Response;

        public sealed record Failure(string Message) : Response;
    }
}
