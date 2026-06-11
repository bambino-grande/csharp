using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models.Results;

public abstract record TrainResult
{
    private TrainResult() { }

    public sealed record Success : TrainResult;

    public sealed record SuccessWithTimeOutput(Time TotalTime) : TrainResult;

    public sealed record Failure(IError Error) : TrainResult;
}
