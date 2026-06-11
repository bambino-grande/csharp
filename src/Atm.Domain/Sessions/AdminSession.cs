namespace Atm.Domain.Sessions;

public sealed record AdminSession(Guid Key) : AtmSession(Key);
