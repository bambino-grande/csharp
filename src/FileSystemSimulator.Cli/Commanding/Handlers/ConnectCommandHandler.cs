using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class ConnectCommandHandler : CommandHandlerBase
{
    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("connect", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());

        string address = request.Current;
        string mode = "local";

        if (request.MoveNext())
        {
            if (!request.Current.Equals("-m", StringComparison.OrdinalIgnoreCase))
                return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

            if (!request.MoveNext())
                return new OperationCreateResult.Failure(new MissingArgumentError());

            mode = request.Current;

            if (request.MoveNext())
                return new OperationCreateResult.Failure(new InvalidOperationArgumentError());
        }

        return new OperationCreateResult.Success(new ConnectOperation(address, mode));
    }
}
