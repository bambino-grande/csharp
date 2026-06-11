using FileSystemSimulator.Core.FileSystems;
using FileSystemSimulator.Core.Operations;
using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Paths;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;
using FileSystemSimulator.Core.Tree.Visitors;
using FileSystemSimulator.Cli.Commanding;
using FileSystemSimulator.Cli.Infrastructure;
using FileSystemSimulator.Cli.Output;
using FileSystemSimulator.Cli.Parsing;

namespace FileSystemSimulator.Cli;

public static class Program
{
    public static void Main()
    {
        var output = new ConsoleOutput();

        var driverFactory = new FileSystemDriverFactory();
        var pathResolver = new PathResolver();
        var fileSystem = new FileSystem(driverFactory, pathResolver);

        var session = new SessionContext(fileSystem);

        var treeConfig = new TreeVisualizationConfig();

        IFileShowMode? ResolveFileShowMode(string mode)
        {
            if (mode.Equals("console", StringComparison.OrdinalIgnoreCase))
                return new ConsoleFileShowMode(output);

            return null;
        }

        IFileSystemVisitor CreateVisitor(int depth)
            => new ListingVisitor(output, treeConfig, depth);

        ICommandHandler chain = new CommandHandlerChainFactory(CreateVisitor, ResolveFileShowMode).Create();

        output.WriteLine(string.Empty);
        output.WriteLine("Welcome to the file system simulator!");
        output.WriteLine("Operations: connect, disconnect, tree goto, tree list, file show, file move, file copy, file delete, file rename");
        output.WriteLine("To exit the session please type 'exit'");
        output.WriteLine(string.Empty);

        while (true)
        {
            output.Write(session.FileSystem.IsConnected ? $"{session.FileSystem.CurrentUnixPath}> " : "fs> ");

            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            IReadOnlyList<string> tokens = CommandLineTokenizer.Tokenize(line);
            if (tokens.Count == 0)
                continue;

            IEnumerator<string> request = tokens.GetEnumerator();
            if (!request.MoveNext())
                continue;

            OperationCreateResult createResult = chain.Apply(request);

            if (createResult is OperationCreateResult.Failure createFail)
            {
                output.WriteLine($"Error: {createFail.Error.GetType().Name}");
                continue;
            }

            IFileSystemOperation operation = ((OperationCreateResult.Success)createResult).Operation;

            OperationExecutionResult execResult = operation.Execute(session);

            if (execResult is OperationExecutionResult.Failure execFail)
            {
                output.WriteLine($"Error: {execFail.Error.GetType().Name}");
            }
            else if (execResult is OperationExecutionResult.Success ok && !string.IsNullOrWhiteSpace(ok.Message))
            {
                output.WriteLine(ok.Message);
            }
        }
    }
}
