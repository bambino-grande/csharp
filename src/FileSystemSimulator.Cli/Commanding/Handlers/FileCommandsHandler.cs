using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class FileCommandsHandler : CommandHandlerBase
{
    private readonly ICommandHandler _subChain;

    public FileCommandsHandler(ICommandHandler subChain)
    {
        _subChain = subChain;
    }

    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("file", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());

        return _subChain.Apply(request);
    }
}
