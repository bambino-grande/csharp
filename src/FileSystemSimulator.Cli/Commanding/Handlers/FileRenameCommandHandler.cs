using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class FileRenameCommandHandler : CommandHandlerBase
{
    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("rename", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string path = request.Current;

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string name = request.Current;

        if (request.MoveNext())
            return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

        return new OperationCreateResult.Success(new FileRenameOperation(path, name));
    }
}
