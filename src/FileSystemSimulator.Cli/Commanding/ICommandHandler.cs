using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding;

public interface ICommandHandler
{
    OperationCreateResult Apply(IEnumerator<string> request);

    ICommandHandler AddNext(ICommandHandler nextHandler);
}
