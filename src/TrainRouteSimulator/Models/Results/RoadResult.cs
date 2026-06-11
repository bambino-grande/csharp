using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models.Results;

public abstract record RoadResult
{
    private RoadResult() { }

    public sealed record Success(Time TotalTime) : RoadResult;

    public sealed record Failure(IError Error) : RoadResult;
}
