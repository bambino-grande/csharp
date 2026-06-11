using Atm.Domain.ValueObjects;

namespace Atm.Application.Contracts.Accounts.Models;

public sealed record AccountDto(AccountNumber AccountNumber, Price Balance);
