using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models.Results;

public abstract record RouteResult
{
    private RouteResult() { }

    public sealed record Success(Time TotalTime) : RouteResult;

    public sealed record Failure(IError Error) : RouteResult;
}
