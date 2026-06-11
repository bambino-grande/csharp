using Atm.Domain.ValueObjects;

namespace Atm.Domain.Accounts.Results;

public abstract record WithdrawResult
{
    private WithdrawResult() { }

    public sealed record Success(Price NewBalance) : WithdrawResult;

    public sealed record InvalidAmount : WithdrawResult;

    public sealed record InsufficientFunds(Price CurrentBalance) : WithdrawResult;
}
