using Atm.Application.Contracts.Accounts.Operations;
using Atm.Application.Services;
using Atm.Domain.Accounts;
using Atm.Domain.History;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;
using Atm.Tests.Mocks;
using Xunit;

namespace Atm.Tests;

public sealed class AccountServiceTests
{
    [Fact]
    public void Withdraw_WithSufficientBalance_UpdatesAccountAndWritesHistory()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();
        var accountNumber = new AccountNumber(100);
        var pinCode = new PinCode("1234");

        var account = new Account(accountNumber, pinCode, new Price(500m));
        var session = new UserSession(sessionKey, accountNumber);

        var accounts = new RecordingAccountRepository(account);
        var sessions = new RecordingSessionRepository(session);
        var history = new RecordingOperationHistoryRepository();

        var context = new FakePersistenceContext(accounts, sessions, history);
        var service = new AccountService(context);

        // Act
        Withdraw.Response response = service.Withdraw(new Withdraw.Request(sessionKey, new Price(300m)));

        // Assert
        Withdraw.Response.Success success = Assert.IsType<Withdraw.Response.Success>(response);
        Assert.Equal(new Price(200m), success.NewBalance);

        Assert.Equal(1, accounts.UpdateCallCount);
        Assert.NotNull(accounts.LastUpdatedAccount);
        Assert.Equal(accountNumber, accounts.LastUpdatedAccount?.Number);
        Assert.Equal(new Price(200m), accounts.LastUpdatedAccount?.Balance);

        Assert.Equal(1, history.AddCallCount);
        Assert.NotNull(history.LastAddedRecord);

        OperationRecord? record = history.LastAddedRecord;
        Assert.Equal(accountNumber, record.AccountNumber);
        Assert.Equal(OperationType.Withdraw, record.Type);
        Assert.Equal(new Price(300m), record.Amount);
        Assert.Equal(new Price(200m), record.BalanceAfter);
        Assert.NotEqual(default, record.OccurredAt);
    }

    [Fact]
    public void Withdraw_WithInsufficientBalance_ReturnsFailure_AndDoesNotSave()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();
        var accountNumber = new AccountNumber(200);
        var pinCode = new PinCode("1234");

        var account = new Account(accountNumber, pinCode, new Price(100m));
        var session = new UserSession(sessionKey, accountNumber);

        var accounts = new RecordingAccountRepository(account);
        var sessions = new RecordingSessionRepository(session);
        var history = new RecordingOperationHistoryRepository();

        var context = new FakePersistenceContext(accounts, sessions, history);
        var service = new AccountService(context);

        // Act
        Withdraw.Response response = service.Withdraw(new Withdraw.Request(sessionKey, new Price(200m)));

        // Assert
        Withdraw.Response.Failure failure = Assert.IsType<Withdraw.Response.Failure>(response);
        Assert.Equal("Insufficient funds", failure.Message);

        Assert.Equal(0, accounts.UpdateCallCount);
        Assert.Equal(0, history.AddCallCount);
    }

    [Fact]
    public void Deposit_UpdatesAccountAndWritesHistory()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();
        var accountNumber = new AccountNumber(300);
        var pinCode = new PinCode("1234");

        var account = new Account(accountNumber, pinCode, new Price(100m));
        var session = new UserSession(sessionKey, accountNumber);

        var accounts = new RecordingAccountRepository(account);
        var sessions = new RecordingSessionRepository(session);
        var history = new RecordingOperationHistoryRepository();

        var context = new FakePersistenceContext(accounts, sessions, history);
        var service = new AccountService(context);

        // Act
        Deposit.Response response = service.Deposit(new Deposit.Request(sessionKey, new Price(50m)));

        // Assert
        Deposit.Response.Success success = Assert.IsType<Deposit.Response.Success>(response);
        Assert.Equal(new Price(150m), success.NewBalance);

        Assert.Equal(1, accounts.UpdateCallCount);
        Assert.NotNull(accounts.LastUpdatedAccount);
        Assert.Equal(accountNumber, accounts.LastUpdatedAccount?.Number);
        Assert.Equal(new Price(150m), accounts.LastUpdatedAccount?.Balance);

        Assert.Equal(1, history.AddCallCount);
        Assert.NotNull(history.LastAddedRecord);

        OperationRecord? record = history.LastAddedRecord;
        Assert.Equal(accountNumber, record.AccountNumber);
        Assert.Equal(OperationType.Deposit, record.Type);
        Assert.Equal(new Price(50m), record.Amount);
        Assert.Equal(new Price(150m), record.BalanceAfter);
        Assert.NotEqual(default, record.OccurredAt);
    }
}
