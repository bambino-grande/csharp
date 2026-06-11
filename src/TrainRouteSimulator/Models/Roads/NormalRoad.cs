using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.Results;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models.Roads;

public sealed class NormalRoad : IRoad
{
    private readonly Distance _length;

    public NormalRoad(Distance length)
    {
        _length = length;
    }

    public RoadResult Pass(Train train)
    {
        TrainResult travelResult = train.Travel(_length);

        if (travelResult is TrainResult.SuccessWithTimeOutput(var time))
            return new RoadResult.Success(time);

        if (travelResult is TrainResult.Failure failure)
            return new RoadResult.Failure(failure.Error);

        return new RoadResult.Failure(new ErrorTypes.TravelFailedError());
    }
}