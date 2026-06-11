using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.Results;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models.Roads;

public sealed class PoweredRoad : IRoad
{
    private readonly Distance _length;

    private readonly Force _force;

    public PoweredRoad(Distance length, Force force)
    {
        _length = length;
        _force = force;
    }

    public RoadResult Pass(Train train)
    {
        TrainResult applyForce = train.TryApplyForce(_force);
        if (applyForce is TrainResult.Failure(IError error1))
            return new RoadResult.Failure(error1);

        TrainResult travelResult = train.Travel(_length);

        if (travelResult is TrainResult.SuccessWithTimeOutput(var time))
        {
            TrainResult reset = train.ResetAcceleration();
            if (reset is TrainResult.Failure(IError error2))
                return new RoadResult.Failure(error2);

            return new RoadResult.Success(time);
        }

        if (travelResult is TrainResult.Failure(IError error3))
            return new RoadResult.Failure(error3);

        return new RoadResult.Failure(new ErrorTypes.TravelFailedError());
    }
}