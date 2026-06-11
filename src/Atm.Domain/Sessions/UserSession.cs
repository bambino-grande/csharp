using Atm.Domain.ValueObjects;

namespace Atm.Domain.Sessions;

public sealed record UserSession(Guid Key, AccountNumber AccountNumber) : AtmSession(Key);
