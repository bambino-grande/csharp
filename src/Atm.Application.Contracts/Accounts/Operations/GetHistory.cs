using Atm.Application.Contracts.Accounts.Models;

namespace Atm.Application.Contracts.Accounts.Operations;

public static class GetHistory
{
    public sealed record Request(Guid SessionKey);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(IReadOnlyCollection<OperationRecordDto> Operations) : Response;

        public sealed record Unauthorized : Response;

        public sealed record Failure(string Message) : Response;
    }
}
