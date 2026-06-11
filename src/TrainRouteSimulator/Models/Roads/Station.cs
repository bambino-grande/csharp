using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.Results;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models.Roads;

public sealed class Station : IRoad
{
    private readonly Speed _maxSpeedLimit;

    private readonly Time _stopDuration;

    public Station(Speed maxSpeed, Time stopDuration)
    {
        _maxSpeedLimit = maxSpeed;
        _stopDuration = stopDuration;
    }

    public RoadResult Pass(Train train)
    {
        if (train.Speed > _maxSpeedLimit)
            return new RoadResult.Failure(new ErrorTypes.StationSpeedLimitExceededError());

        TrainResult stopResult = train.Stop(_stopDuration);

        if (stopResult is TrainResult.SuccessWithTimeOutput(var time))
            return new RoadResult.Success(time);

        if (stopResult is TrainResult.Failure(IError error))
            return new RoadResult.Failure(error);

        return new RoadResult.Failure(new ErrorTypes.StopFailedError());
    }
}
