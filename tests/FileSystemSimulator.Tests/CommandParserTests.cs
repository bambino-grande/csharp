using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;
using FileSystemSimulator.Core.Tree.Visitors;
using FileSystemSimulator.Cli.Commanding;
using FileSystemSimulator.Cli.Parsing;
using FileSystemSimulator.Tests.Mocks;
using Xunit;

namespace FileSystemSimulator.Tests;

public sealed class CommandParserTests
{
    [Fact]
    public void ConnectCommand_WithOnlyAddress_CallsFileSystemConnectWithDefaultMode()
    {
        // Arrange
        var fileSystem = new FakeFileSystem();
        var session = new SessionContext(fileSystem);

        ICommandHandler chain = CreateChain();
        IEnumerator<string> request = CreateRequest(@"connect C:\Root");

        // Act
        OperationCreateResult createResult = chain.Apply(request);

        // Assert
        OperationCreateResult.Success success = Assert.IsType<OperationCreateResult.Success>(createResult);
        Assert.IsType<ConnectOperation>(success.Operation);

        OperationExecutionResult executionResult = success.Operation.Execute(session);
        Assert.IsType<OperationExecutionResult.Success>(executionResult);

        Assert.Equal(@"C:\Root", fileSystem.LastConnectRootPath);
        Assert.Equal("local", fileSystem.LastConnectMode);
    }

    [Fact]
    public void ConnectCommand_WithModeFlag_CallsFileSystemConnectWithProvidedMode()
    {
        // Arrange
        var fileSystem = new FakeFileSystem();
        var session = new SessionContext(fileSystem);

        ICommandHandler chain = CreateChain();
        IEnumerator<string> request = CreateRequest(@"connect C:\Root -m local");

        // Act
        OperationCreateResult createResult = chain.Apply(request);

        // Assert
        OperationCreateResult.Success success = Assert.IsType<OperationCreateResult.Success>(createResult);
        Assert.IsType<ConnectOperation>(success.Operation);

        OperationExecutionResult executionResult = success.Operation.Execute(session);
        Assert.IsType<OperationExecutionResult.Success>(executionResult);

        Assert.Equal(@"C:\Root", fileSystem.LastConnectRootPath);
        Assert.Equal("local", fileSystem.LastConnectMode);
    }

    [Fact]
    public void DisconnectCommand_CallsFileSystemDisconnect()
    {
        // Arrange
        var fileSystem = new FakeFileSystem();
        var session = new SessionContext(fileSystem);

        ICommandHandler chain = CreateChain();
        IEnumerator<string> request = CreateRequest("disconnect");

        // Act
        OperationCreateResult createResult = chain.Apply(request);

        // Assert
        OperationCreateResult.Success success = Assert.IsType<OperationCreateResult.Success>(createResult);
        Assert.IsType<DisconnectOperation>(success.Operation);

        OperationExecutionResult executionResult = success.Operation.Execute(session);
        Assert.IsType<OperationExecutionResult.Success>(executionResult);

        Assert.True(fileSystem.DisconnectWasCalled);
    }

    [Fact]
    public void TreeGotoCommand_CallsFileSystemTreeGotoWithPath()
    {
        // Arrange
        var fileSystem = new FakeFileSystem();
        var session = new SessionContext(fileSystem);

        ICommandHandler chain = CreateChain();
        IEnumerator<string> request = CreateRequest("tree goto ./docs");

        // Act
        OperationCreateResult createResult = chain.Apply(request);

        // Assert
        OperationCreateResult.Success success = Assert.IsType<OperationCreateResult.Success>(createResult);
        Assert.IsType<TreeGotoOperation>(success.Operation);

        OperationExecutionResult executionResult = success.Operation.Execute(session);
        Assert.IsType<OperationExecutionResult.Success>(executionResult);

        Assert.Equal("./docs", fileSystem.LastTreeGotoPath);
    }

    [Fact]
    public void TreeListCommand_WithDepthFlag_CallsFileSystemTreeListWithDepth()
    {
        // Arrange
        var fileSystem = new FakeFileSystem();
        var session = new SessionContext(fileSystem);

        ICommandHandler chain = CreateChain();
        IEnumerator<string> request = CreateRequest("tree list -d 2");

        // Act
        OperationCreateResult createResult = chain.Apply(request);

        // Assert
        OperationCreateResult.Success success = Assert.IsType<OperationCreateResult.Success>(createResult);
        Assert.IsType<TreeListOperation>(success.Operation);

        OperationExecutionResult executionResult = success.Operation.Execute(session);
        Assert.IsType<OperationExecutionResult.Success>(executionResult);

        Assert.Equal(2, fileSystem.LastTreeListDepth);
        Assert.NotNull(fileSystem.LastTreeListVisitor);
    }

    [Fact]
    public void FileShowCommand_CallsFileSystemFileShowWithPathAndMode()
    {
        // Arrange
        var fileSystem = new FakeFileSystem();
        var session = new SessionContext(fileSystem);

        ICommandHandler chain = CreateChain();
        IEnumerator<string> request = CreateRequest("file show readme.txt -m console");

        // Act
        OperationCreateResult createResult = chain.Apply(request);

        // Assert
        OperationCreateResult.Success success = Assert.IsType<OperationCreateResult.Success>(createResult);
        Assert.IsType<FileShowOperation>(success.Operation);

        OperationExecutionResult executionResult = success.Operation.Execute(session);
        Assert.IsType<OperationExecutionResult.Success>(executionResult);

        Assert.Equal("readme.txt", fileSystem.LastFileShowPath);
        Assert.NotNull(fileSystem.LastFileShowMode);
    }

    private static ICommandHandler CreateChain()
    {
        Func<int, IFileSystemVisitor> visitorFactory = _ => new FakeVisitor();
        Func<string, IFileShowMode?> fileShowModeResolver = _ => new FakeFileShowMode();

        return new CommandHandlerChainFactory(visitorFactory, fileShowModeResolver).Create();
    }

    private static IEnumerator<string> CreateRequest(string commandLine)
    {
        IReadOnlyList<string> tokens = CommandLineTokenizer.Tokenize(commandLine);
        Assert.NotEmpty(tokens);

        IEnumerator<string> request = tokens.GetEnumerator();
        Assert.True(request.MoveNext());

        return request;
    }
}
