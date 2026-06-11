using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Abstractions.Queries;
using Atm.Domain.Accounts;

namespace Atm.Tests.Mocks;

internal sealed class RecordingAccountRepository : IAccountRepository
{
    private readonly List<Account> _accounts;

    public RecordingAccountRepository(params Account[] accounts)
    {
        _accounts = accounts.ToList();
    }

    public int UpdateCallCount { get; private set; }

    public Account? LastUpdatedAccount { get; private set; }

    public Account Add(Account account)
    {
        _accounts.Add(account);
        return account;
    }

    public Account Update(Account account)
    {
        UpdateCallCount++;
        LastUpdatedAccount = account;
        return account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        if (query.Numbers.Length == 0)
            return _accounts;

        return _accounts.Where(a => query.Numbers.Contains(a.Number));
    }
}
