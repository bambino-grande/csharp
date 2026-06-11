using Atm.Domain.ValueObjects;

namespace Atm.Application.Contracts.Accounts.Operations;

public static class Withdraw
{
    public sealed record Request(Guid SessionKey, Price Amount);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(Price NewBalance) : Response;

        public sealed record Unauthorized : Response;

        public sealed record Failure(string Message) : Response;
    }
}
