using Atm.Application.Abstractions.Queries;
using Atm.Domain.Sessions;

namespace Atm.Application.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    AtmSession Add(AtmSession session);

    void Remove(Guid key);

    IEnumerable<AtmSession> Query(SessionQuery query);
}
