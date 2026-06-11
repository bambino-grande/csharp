using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class TreeCommandsHandler : CommandHandlerBase
{
    private readonly ICommandHandler _subChain;

    public TreeCommandsHandler(ICommandHandler subChain)
    {
        _subChain = subChain;
    }

    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("tree", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());

        return _subChain.Apply(request);
    }
}
