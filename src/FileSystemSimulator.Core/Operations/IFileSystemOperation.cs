using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public interface IFileSystemOperation
{
    OperationExecutionResult Execute(SessionContext session);
}
