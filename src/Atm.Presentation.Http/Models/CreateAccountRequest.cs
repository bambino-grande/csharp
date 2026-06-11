namespace Atm.Presentation.Http.Models;

public sealed record CreateAccountRequest(long AccountNumber, string PinCode, decimal InitialBalance);
