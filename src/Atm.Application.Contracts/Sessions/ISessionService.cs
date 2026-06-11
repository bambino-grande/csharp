using Atm.Application.Contracts.Sessions.Operations;

namespace Atm.Application.Contracts.Sessions;

public interface ISessionService
{
    CreateUserSession.Response CreateUser(CreateUserSession.Request request);

    CreateAdminSession.Response CreateAdmin(CreateAdminSession.Request request);
}
