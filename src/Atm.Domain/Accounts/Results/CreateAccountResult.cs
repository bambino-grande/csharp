namespace Atm.Domain.Accounts.Results;

public abstract record CreateAccountResult
{
    private CreateAccountResult() { }

    public sealed record Success : CreateAccountResult;

    public sealed record InvalidInput(string Message) : CreateAccountResult;

    public sealed record AlreadyExists : CreateAccountResult;
}
