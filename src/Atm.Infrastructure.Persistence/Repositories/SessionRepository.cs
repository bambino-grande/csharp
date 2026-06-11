using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Abstractions.Queries;
using Atm.Domain.Sessions;

namespace Atm.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, AtmSession> _values = [];

    public AtmSession Add(AtmSession session)
    {
        if (_values.ContainsKey(session.Key))
            throw new InvalidOperationException("Session already exists");

        _values.Add(session.Key, session);
        return session;
    }

    public void Remove(Guid key)
    {
        _values.Remove(key);
    }

    public IEnumerable<AtmSession> Query(SessionQuery query)
    {
        return _values.Values
            .Where(x => query.Keys is [] || query.Keys.Contains(x.Key));
    }
}
