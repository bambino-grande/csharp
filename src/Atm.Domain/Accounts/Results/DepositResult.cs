using Atm.Domain.ValueObjects;

namespace Atm.Domain.Accounts.Results;

public abstract record DepositResult
{
    private DepositResult() { }

    public sealed record Success(Price NewBalance) : DepositResult;

    public sealed record InvalidAmount : DepositResult;
}
