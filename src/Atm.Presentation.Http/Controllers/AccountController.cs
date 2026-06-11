using Atm.Application.Contracts.Accounts;
using Atm.Application.Contracts.Accounts.Models;
using Atm.Application.Contracts.Accounts.Operations;
using Atm.Presentation.Http.Models;
using Atm.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Atm.Presentation.Http.Controllers;

[ApiController]
[Route("/api/account")]
public sealed class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public ActionResult<AccountDto> Create(
        [FromHeader(Name = "X-Session-Key")] Guid sessionKey,
        [FromBody] CreateAccountRequest httpRequest)
    {
        if (sessionKey == Guid.Empty) return Unauthorized();

        var request = new CreateAccount.Request(
            sessionKey,
            new AccountNumber(httpRequest.AccountNumber),
            new PinCode(httpRequest.PinCode ?? string.Empty),
            new Price(httpRequest.InitialBalance));

        CreateAccount.Response response = _accountService.Create(request);

        return response switch
        {
            CreateAccount.Response.Success success => Ok(success.Account),
            CreateAccount.Response.Unauthorized => Unauthorized(),
            CreateAccount.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("balance")]
    public ActionResult<decimal> GetAccountBalance([FromHeader(Name = "X-Session-Key")] Guid sessionKey)
    {
        if (sessionKey == Guid.Empty) return Unauthorized();

        var request = new GetBalance.Request(sessionKey);
        GetBalance.Response response = _accountService.GetBalance(request);

        return response switch
        {
            GetBalance.Response.Success success => Ok(success.Balance.Value),
            GetBalance.Response.Unauthorized => Unauthorized(),
            GetBalance.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("deposit")]
    public ActionResult<decimal> DepositMoney(
        [FromHeader(Name = "X-Session-Key")] Guid sessionKey,
        [FromBody] AmountRequest httpRequest)
    {
        if (sessionKey == Guid.Empty) return Unauthorized();

        var request = new Deposit.Request(sessionKey, new Price(httpRequest.Amount));
        Deposit.Response response = _accountService.Deposit(request);

        return response switch
        {
            Deposit.Response.Success success => Ok(success.NewBalance.Value),
            Deposit.Response.Unauthorized => Unauthorized(),
            Deposit.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdraw")]
    public ActionResult<decimal> WithdrawMoney(
        [FromHeader(Name = "X-Session-Key")] Guid sessionKey,
        [FromBody] AmountRequest httpRequest)
    {
        if (sessionKey == Guid.Empty) return Unauthorized();

        var request = new Withdraw.Request(sessionKey, new Price(httpRequest.Amount));
        Withdraw.Response response = _accountService.Withdraw(request);

        return response switch
        {
            Withdraw.Response.Success success => Ok(success.NewBalance.Value),
            Withdraw.Response.Unauthorized => Unauthorized(),
            Withdraw.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("history")]
    public ActionResult<IReadOnlyCollection<OperationRecordDto>> GetAccountHistory(
        [FromHeader(Name = "X-Session-Key")] Guid sessionKey)
    {
        if (sessionKey == Guid.Empty) return Unauthorized();

        var request = new GetHistory.Request(sessionKey);
        GetHistory.Response response = _accountService.GetHistory(request);

        return response switch
        {
            GetHistory.Response.Success success => Ok(success.Operations),
            GetHistory.Response.Unauthorized => Unauthorized(),
            GetHistory.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
