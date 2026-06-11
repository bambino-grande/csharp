using Atm.Domain.ValueObjects;

namespace Atm.Application.Contracts.Accounts.Operations;

public static class GetBalance
{
    public sealed record Request(Guid SessionKey);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(Price Balance) : Response;

        public sealed record Unauthorized : Response;

        public sealed record Failure(string Message) : Response;
    }
}
