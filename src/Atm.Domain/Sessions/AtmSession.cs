namespace Atm.Domain.Sessions;

public abstract record AtmSession(Guid Key)
{
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
