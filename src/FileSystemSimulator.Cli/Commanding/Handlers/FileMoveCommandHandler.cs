using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class FileMoveCommandHandler : CommandHandlerBase
{
    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("move", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string src = request.Current;

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string dst = request.Current;

        if (request.MoveNext())
            return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

        return new OperationCreateResult.Success(new FileMoveOperation(src, dst));
    }
}
