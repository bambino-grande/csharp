using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class DisconnectOperation : IFileSystemOperation
{
    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.Disconnect();
}
