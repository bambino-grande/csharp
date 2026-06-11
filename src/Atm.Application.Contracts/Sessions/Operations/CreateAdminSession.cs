using Atm.Application.Contracts.Sessions.Models;

namespace Atm.Application.Contracts.Sessions.Operations;

public static class CreateAdminSession
{
    public sealed record Request(string SystemPassword);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(SessionDto Session) : Response;

        public sealed record Unauthorized : Response;

        public sealed record Failure(string Message) : Response;
    }
}
