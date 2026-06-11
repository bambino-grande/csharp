using Atm.Application.Contracts.Sessions;
using Atm.Application.Contracts.Sessions.Models;
using Atm.Application.Contracts.Sessions.Operations;
using Atm.Presentation.Http.Models;
using Atm.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Atm.Presentation.Http.Controllers;

[ApiController]
[Route("/api/session")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public ActionResult<SessionDto> CreateUser([FromBody] CreateUserSessionRequest httpRequest)
    {
        var request = new CreateUserSession.Request(
            new AccountNumber(httpRequest.AccountNumber),
            new PinCode(httpRequest.PinCode ?? string.Empty));

        CreateUserSession.Response response = _sessionService.CreateUser(request);

        return response switch
        {
            CreateUserSession.Response.Success success => Ok(success.Session),
            CreateUserSession.Response.Unauthorized => Unauthorized(),
            CreateUserSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public ActionResult<SessionDto> CreateAdmin([FromBody] CreateAdminSessionRequest httpRequest)
    {
        var request = new CreateAdminSession.Request(httpRequest.SystemPassword ?? string.Empty);
        CreateAdminSession.Response response = _sessionService.CreateAdmin(request);

        return response switch
        {
            CreateAdminSession.Response.Success success => Ok(success.Session),
            CreateAdminSession.Response.Unauthorized => Unauthorized(),
            CreateAdminSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
