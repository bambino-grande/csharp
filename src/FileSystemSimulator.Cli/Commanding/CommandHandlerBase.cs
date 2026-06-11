using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding;

public abstract class CommandHandlerBase : ICommandHandler
{
    private ICommandHandler? _next;

    public abstract OperationCreateResult Apply(IEnumerator<string> request);

    public ICommandHandler AddNext(ICommandHandler nextHandler)
    {
        if (_next is null)
            _next = nextHandler;
        else
            _next.AddNext(nextHandler);

        return this;
    }

    protected OperationCreateResult CallNext(IEnumerator<string> request)
        => _next?.Apply(request) ?? new OperationCreateResult.Failure(new InvalidCommandError());
}
