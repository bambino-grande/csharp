using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.Results;
using TrainRouteSimulator.Models.Roads;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models;

public sealed class Route
{
    private readonly IReadOnlyCollection<IRoad> _roads;

    public Route(IEnumerable<IRoad> roads)
    {
        if (roads == null)
            _roads = Array.Empty<IRoad>();
        else
            _roads = new List<IRoad>(roads).AsReadOnly();
    }

    public RouteResult Run(Train train, Speed endSpeedLimit)
    {
        var total = Time.Create();

        foreach (IRoad road in _roads)
        {
            RoadResult result = road.Pass(train);

            if (result is RoadResult.Success success)
                total += success.TotalTime;
            else if (result is RoadResult.Failure failure)
                return new RouteResult.Failure(failure.Error);
        }

        if (train.Speed > endSpeedLimit)
            return new RouteResult.Failure(new ErrorTypes.EndSpeedLimitExceededError());

        return new RouteResult.Success(total);
    }
}
