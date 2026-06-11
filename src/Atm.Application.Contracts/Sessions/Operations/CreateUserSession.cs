using Atm.Application.Contracts.Sessions.Models;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Contracts.Sessions.Operations;

public static class CreateUserSession
{
    public sealed record Request(AccountNumber AccountNumber, PinCode PinCode);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(SessionDto Session) : Response;

        public sealed record Unauthorized : Response;

        public sealed record Failure(string Message) : Response;
    }
}
