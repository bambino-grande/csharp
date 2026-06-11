using Atm.Domain.Accounts.Results;
using Atm.Domain.ValueObjects;

namespace Atm.Domain.Accounts;

public sealed class Account
{
    public AccountNumber Number { get; }

    public PinCode PinCode { get; }

    public Price Balance { get; private set; }

    public bool VerifyPin(PinCode pinCode) =>
        string.Equals(PinCode.Value, pinCode.Value, StringComparison.Ordinal);

    public Account(AccountNumber number, PinCode pinCode, Price balance)
    {
        Number = number;
        PinCode = pinCode;
        Balance = balance;
    }

    public DepositResult Deposit(Price amount)
    {
        if (!amount.IsPositive)
            return new DepositResult.InvalidAmount();

        Balance += amount;
        return new DepositResult.Success(Balance);
    }

    public WithdrawResult Withdraw(Price amount)
    {
        if (!amount.IsPositive)
            return new WithdrawResult.InvalidAmount();

        if (Balance < amount)
            return new WithdrawResult.InsufficientFunds(Balance);

        Balance -= amount;
        return new WithdrawResult.Success(Balance);
    }
}
