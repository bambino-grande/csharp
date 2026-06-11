namespace Atm.Presentation.Http.Models;

public sealed record CreateUserSessionRequest(long AccountNumber, string PinCode);
