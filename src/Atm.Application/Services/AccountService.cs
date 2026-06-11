using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Queries;
using Atm.Application.Contracts.Accounts;
using Atm.Application.Contracts.Accounts.Models;
using Atm.Application.Contracts.Accounts.Operations;
using Atm.Application.Mapping;
using Atm.Domain.Accounts;
using Atm.Domain.Accounts.Results;
using Atm.Domain.History;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Services;

internal sealed class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;

    public AccountService(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateAccount.Response Create(CreateAccount.Request request)
    {
        if (!TryGetAdminSession(request.SessionKey, out _))
            return new CreateAccount.Response.Unauthorized();

        if (request.AccountNumber.Value <= 0m)
            return new CreateAccount.Response.Failure("Account number must be positive");

        if (string.IsNullOrWhiteSpace(request.PinCode.Value))
            return new CreateAccount.Response.Failure("PIN code must be provided");

        if (request.InitialBalance.Value < 0m)
            return new CreateAccount.Response.Failure("Initial balance must be non-negative");

        Account? existing = _context.Accounts
            .Query(new AccountQuery(new[] { request.AccountNumber }))
            .SingleOrDefault();

        if (existing is not null)
            return new CreateAccount.Response.Failure("Account already exists");

        var account = new Account(request.AccountNumber, request.PinCode, request.InitialBalance);

        try
        {
            account = _context.Accounts.Add(account);
        }
        catch (InvalidOperationException ex)
        {
            return new CreateAccount.Response.Failure(ex.Message);
        }

        return new CreateAccount.Response.Success(account.MapToDto());
    }

    public GetBalance.Response GetBalance(GetBalance.Request request)
    {
        if (!TryGetUserAccount(request.SessionKey, out Account? account, out _))
            return new GetBalance.Response.Unauthorized();

        if (account is null)
            return new GetBalance.Response.Unauthorized();
        return new GetBalance.Response.Success(account.Balance);
    }

    public Deposit.Response Deposit(Deposit.Request request)
    {
        if (!TryGetUserAccount(request.SessionKey, out Account? account, out AccountNumber number))
            return new Deposit.Response.Unauthorized();

        if (account is null)
            return new Deposit.Response.Unauthorized();
        DepositResult result = account.Deposit(request.Amount);

        return result switch
        {
            DepositResult.Success success => OnAccountOperationSuccess(
                number,
                account,
                OperationType.Deposit,
                request.Amount,
                success.NewBalance,
                () => new Deposit.Response.Success(success.NewBalance)),

            DepositResult.InvalidAmount => new Deposit.Response.Failure("Amount must be positive"),

            _ => new Deposit.Response.Failure("Unknown error"),
        };
    }

    public Withdraw.Response Withdraw(Withdraw.Request request)
    {
        if (!TryGetUserAccount(request.SessionKey, out Account? account, out AccountNumber number))
            return new Withdraw.Response.Unauthorized();

        if (account is null)
            return new Withdraw.Response.Unauthorized();
        WithdrawResult result = account.Withdraw(request.Amount);

        return result switch
        {
            WithdrawResult.Success success => OnAccountOperationSuccess(
                number,
                account,
                OperationType.Withdraw,
                request.Amount,
                success.NewBalance,
                () => new Withdraw.Response.Success(success.NewBalance)),

            WithdrawResult.InvalidAmount => new Withdraw.Response.Failure("Amount must be positive"),

            WithdrawResult.InsufficientFunds => new Withdraw.Response.Failure("Insufficient funds"),

            _ => new Withdraw.Response.Failure("Unknown error"),
        };
    }

    public GetHistory.Response GetHistory(GetHistory.Request request)
    {
        if (!TryGetUserAccount(request.SessionKey, out _, out AccountNumber number))
            return new GetHistory.Response.Unauthorized();

        OperationRecordDto[] ops = _context.OperationHistory
            .Query(new OperationHistoryQuery(new[] { number }))
            .Select(x => x.MapToDto())
            .ToArray();

        return new GetHistory.Response.Success(ops);
    }

    private TResponse OnAccountOperationSuccess<TResponse>(
        AccountNumber accountNumber,
        Account account,
        OperationType type,
        Price amount,
        Price newBalance,
        Func<TResponse> buildResponse)
    {
        _context.Accounts.Update(account);

        _context.OperationHistory.Add(new OperationRecord(
            new OperationRecordId(Guid.NewGuid()),
            accountNumber,
            type,
            amount,
            newBalance,
            DateTimeOffset.UtcNow));

        return buildResponse();
    }

    private bool TryGetUserAccount(Guid sessionKey, out Account? account, out AccountNumber accountNumber)
    {
        account = null;
        accountNumber = default;

        if (!TryGetUserSession(sessionKey, out UserSession? userSession))
            return false;

        if (userSession is null)
            return false;
        accountNumber = userSession.AccountNumber;

        account = _context.Accounts
            .Query(new AccountQuery(new[] { accountNumber }))
            .SingleOrDefault();

        return account is not null;
    }

    private bool TryGetUserSession(Guid sessionKey, out UserSession? userSession)
    {
        userSession = null;

        AtmSession? session = _context.Sessions
            .Query(new SessionQuery(new[] { sessionKey }))
            .SingleOrDefault();

        userSession = session as UserSession;
        return userSession is not null;
    }

    private bool TryGetAdminSession(Guid sessionKey, out AdminSession? adminSession)
    {
        adminSession = null;

        AtmSession? session = _context.Sessions
            .Query(new SessionQuery(new[] { sessionKey }))
            .SingleOrDefault();

        adminSession = session as AdminSession;
        return adminSession is not null;
    }
}
