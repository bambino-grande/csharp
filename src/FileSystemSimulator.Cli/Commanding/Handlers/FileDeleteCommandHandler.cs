using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class FileDeleteCommandHandler : CommandHandlerBase
{
    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("delete", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());

        string path = request.Current;

        if (request.MoveNext())
            return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

        return new OperationCreateResult.Success(new FileDeleteOperation(path));
    }
}
