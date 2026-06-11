namespace TrainRouteSimulator.Models.Errors;

public interface IError
{
}

public static class ErrorTypes
{
    // train errors
    public sealed record MaxForceExceededError : IError;

    public sealed record TrainCannotMoveError : IError;

    public sealed record NegativeSpeedError : IError;

    public sealed record ZeroStepDistanceError : IError;

    public sealed record StopFailedError : IError;

    // roads errors
    public sealed record StationSpeedLimitExceededError : IError;

    public sealed record ApplyForceError : IError;

    public sealed record ResetAccelerationError : IError;

    public sealed record TravelFailedError : IError;

    // route errors
    public sealed record EndSpeedLimitExceededError : IError;
}