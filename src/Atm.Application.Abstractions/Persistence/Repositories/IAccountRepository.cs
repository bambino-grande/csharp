using Atm.Application.Abstractions.Queries;
using Atm.Domain.Accounts;

namespace Atm.Application.Abstractions.Persistence.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    Account Update(Account account);

    IEnumerable<Account> Query(AccountQuery query);
}
