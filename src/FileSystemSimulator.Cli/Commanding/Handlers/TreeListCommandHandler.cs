using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Cli.Commanding.Handlers;

public sealed class TreeListCommandHandler : CommandHandlerBase
{
    private readonly Func<int, IFileSystemVisitor> _visitorFactory;

    public TreeListCommandHandler(Func<int, IFileSystemVisitor> visitorFactory)
    {
        _visitorFactory = visitorFactory;
    }

    public override OperationCreateResult Apply(IEnumerator<string> request)
    {
        if (!request.Current.Equals("list", StringComparison.OrdinalIgnoreCase))
            return CallNext(request);

        int depth = 1;

        if (request.MoveNext())
        {
            if (!request.Current.Equals("-d", StringComparison.OrdinalIgnoreCase))
                return new OperationCreateResult.Failure(new InvalidOperationArgumentError());

            if (!request.MoveNext())
                return new OperationCreateResult.Failure(new MissingArgumentError());

            if (!int.TryParse(request.Current, out depth) || depth < 0)
                return new OperationCreateResult.Failure(new InvalidDepthError());

            if (request.MoveNext())
                return new OperationCreateResult.Failure(new InvalidOperationArgumentError());
        }

        IFileSystemVisitor visitor = _visitorFactory(depth);
        return new OperationCreateResult.Success(new TreeListOperation(depth, visitor));
    }
}
