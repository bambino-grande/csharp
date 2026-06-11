using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Queries;
using Atm.Application.Configuration;
using Atm.Application.Contracts.Sessions;
using Atm.Application.Contracts.Sessions.Operations;
using Atm.Application.Mapping;
using Atm.Domain.Accounts;
using Atm.Domain.Sessions;

namespace Atm.Application.Services;

internal sealed class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;
    private readonly AdminOptions _adminOptions;

    public SessionService(IPersistenceContext context, AdminOptions adminOptions)
    {
        _context = context;
        _adminOptions = adminOptions;
    }

    public CreateUserSession.Response CreateUser(CreateUserSession.Request request)
    {
        if (request.AccountNumber.Value <= 0)
            return new CreateUserSession.Response.Failure("Account number must be positive");

        if (string.IsNullOrWhiteSpace(request.PinCode.Value))
            return new CreateUserSession.Response.Failure("PIN code must be provided");

        Account? account = _context.Accounts
            .Query(new AccountQuery(new[] { request.AccountNumber }))
            .SingleOrDefault();

        if (account is null)
            return new CreateUserSession.Response.Unauthorized();

        if (!account.VerifyPin(request.PinCode))
            return new CreateUserSession.Response.Unauthorized();

        var session = new UserSession(Guid.NewGuid(), account.Number);
        session = (UserSession)_context.Sessions.Add(session);

        return new CreateUserSession.Response.Success(session.MapToDto());
    }

    public CreateAdminSession.Response CreateAdmin(CreateAdminSession.Request request)
    {
        if (string.IsNullOrWhiteSpace(request.SystemPassword))
            return new CreateAdminSession.Response.Failure("System password must be provided");

        if (!string.Equals(request.SystemPassword, _adminOptions.SystemPassword, StringComparison.Ordinal))
            return new CreateAdminSession.Response.Unauthorized();

        var session = new AdminSession(Guid.NewGuid());
        session = (AdminSession)_context.Sessions.Add(session);

        return new CreateAdminSession.Response.Success(session.MapToDto());
    }
}
