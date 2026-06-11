using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class FileShowCommandHandler : CommandHandlerBase
{
    private readonly Func<string, IFileShowMode?> _modeResolver;

    public FileShowCommandHandler(Func<string, IFileShowMode?> modeResolver)
    {
        _modeResolver = modeResolver;
    }

    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("show", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string path = request.Current;

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());

        if (!request.Current.Equals("-m", StringComparison.OrdinalIgnoreCase))
            return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

        if (!request.MoveNext())
            return new OperationCreateResult.Failure(new MissingArgumentError());
        string mode = request.Current;

        if (request.MoveNext())
            return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

        IFileShowMode? showMode = _modeResolver(mode);
        if (showMode is null)
            return new OperationCreateResult.Failure(new UnsupportedModeError());

        return new OperationCreateResult.Success(new FileShowOperation(path, showMode));
    }
}
