using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Abstractions.Queries;
using Atm.Domain.Sessions;

namespace Atm.Tests.Mocks;

internal sealed class RecordingSessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, AtmSession> _sessions;

    public RecordingSessionRepository(params AtmSession[] sessions)
    {
        _sessions = sessions.ToDictionary(s => s.Key, s => s);
    }

    public AtmSession Add(AtmSession session)
    {
        _sessions[session.Key] = session;
        return session;
    }

    public void Remove(Guid key)
    {
        _sessions.Remove(key);
    }

    public IEnumerable<AtmSession> Query(SessionQuery query)
    {
        if (query.Keys.Length == 0)
            return _sessions.Values;

        return query.Keys
            .Where(key => _sessions.ContainsKey(key))
            .Select(key => _sessions[key]);
    }
}
