using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class FileCopyCommandHandler : CommandHandlerBase
{
    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("copy", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string source = request.Current;

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string destination = request.Current;

        if (request.MoveNext())
            return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

        return new OperationCreateResult.Success(new FileCopyOperation(source, destination));
    }
}
