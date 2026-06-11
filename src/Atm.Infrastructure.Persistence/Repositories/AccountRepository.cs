using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Abstractions.Queries;
using Atm.Domain.Accounts;
using Atm.Domain.ValueObjects;

namespace Atm.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly Dictionary<AccountNumber, Account> _values = [];

    public Account Add(Account account)
    {
        if (_values.ContainsKey(account.Number))
            throw new InvalidOperationException("Account already exists");

        _values.Add(account.Number, account);
        return account;
    }

    public Account Update(Account account)
    {
        _values[account.Number] = account;
        return account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        return _values.Values
            .Where(x => query.Numbers is [] || query.Numbers.Contains(x.Number));
    }
}
