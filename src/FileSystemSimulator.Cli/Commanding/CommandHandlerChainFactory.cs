using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Tree.Visitors;
using FileSystemSimulator.Cli.Commanding.Handlers;

namespace FileSystemSimulator.Cli.Commanding;

public sealed class CommandHandlerChainFactory
{
    private readonly Func<int, IFileSystemVisitor> _visitorFactory;
    private readonly Func<string, IFileShowMode?> _fileShowModeResolver;

    public CommandHandlerChainFactory(
        Func<int, IFileSystemVisitor> visitorFactory,
        Func<string, IFileShowMode?> fileShowModeResolver)
    {
        _visitorFactory = visitorFactory;
        _fileShowModeResolver = fileShowModeResolver;
    }

    public ICommandHandler Create()
    {
        var fileDelete = new FileDeleteCommandHandler();
        var fileCopy = new FileCopyCommandHandler();
        var fileMove = new FileMoveCommandHandler();
        var fileRename = new FileRenameCommandHandler();
        var fileShow = new FileShowCommandHandler(_fileShowModeResolver);

        fileDelete.AddNext(fileCopy)
            .AddNext(fileMove)
            .AddNext(fileRename)
            .AddNext(fileShow);

        var fileGroup = new FileCommandsHandler(fileDelete);

        var treeGoto = new TreeGotoCommandHandler();
        var treeList = new TreeListCommandHandler(_visitorFactory);

        treeGoto.AddNext(treeList);

        var treeGroup = new TreeCommandsHandler(treeGoto);

        var connect = new ConnectCommandHandler();
        var disconnect = new DisconnectCommandHandler();

        connect.AddNext(disconnect)
            .AddNext(fileGroup)
            .AddNext(treeGroup);

        return connect;
    }
}
