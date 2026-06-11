using Atm.Domain.ValueObjects;

namespace Atm.Application.Abstractions.Queries;

public sealed record AccountQuery(AccountNumber[] Numbers);
