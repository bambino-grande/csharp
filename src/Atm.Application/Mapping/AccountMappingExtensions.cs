using Atm.Application.Contracts.Accounts.Models;
using Atm.Domain.Accounts;

namespace Atm.Application.Mapping;

public static class AccountMappingExtensions
{
    public static AccountDto MapToDto(this Account account)
        => new AccountDto(account.Number, account.Balance);
}
