using Atm.Application.Contracts.Sessions.Models;
using Atm.Domain.Sessions;

namespace Atm.Application.Mapping;

public static class SessionMappingExtensions
{
    public static SessionDto MapToDto(this AtmSession session)
        => session switch
        {
            UserSession user => new SessionDto(user.Key, "User"),
            AdminSession admin => new SessionDto(admin.Key, "Admin"),
            _ => new SessionDto(session.Key, "Unknown"),
        };
}
