namespace MessageDistributionSystem.Models.Users;

public abstract record OperationResult
{
    private OperationResult() { }

    public sealed record Success : OperationResult;

    public sealed record MessageIsAlreadyRead : OperationResult;

    public sealed record MessageNotFound : OperationResult;
}