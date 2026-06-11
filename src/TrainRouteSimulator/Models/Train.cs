using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.Results;
using TrainRouteSimulator.Models.ValueObjects;

namespace TrainRouteSimulator.Models;

public sealed class Train
{
    private readonly Weight _weight;

    private readonly Force _maxForce;

    private readonly Time _precision;

    public Speed Speed { get; private set; }

    private Acceleration _acceleration;

    public Train(Weight weight, Force maxForce, Time precision)
    {
        _weight = weight;
        _maxForce = maxForce;
        _precision = precision;
        Speed = Speed.Create();
        _acceleration = Acceleration.Create();
    }

    public TrainResult TryApplyForce(Force force)
    {
        if (Math.Abs(force.Value) > _maxForce.Value)
            return new TrainResult.Failure(new ErrorTypes.MaxForceExceededError());

        _acceleration = CreateAceleration(force, _weight);
        return new TrainResult.Success();
    }

    public TrainResult ResetAcceleration()
    {
        _acceleration = Acceleration.Create();
        return new TrainResult.Success();
    }

    public TrainResult Travel(Distance distance)
    {
        if ((Speed.Value == 0 && _acceleration.Value == 0) || Speed.Value < 0)
            return new TrainResult.Failure(new ErrorTypes.TrainCannotMoveError());

        Distance remainingDistance = distance;
        var totalTime = Time.Create();
        while (remainingDistance.Value > 0)
        {
            decimal deltaVelocity = _acceleration.Value * _precision.Value;
            if (Speed.Value + deltaVelocity < 0)
                return new TrainResult.Failure(new ErrorTypes.NegativeSpeedError());

            var nextSpeed = Speed.Create(Speed.Value + deltaVelocity);

            Distance stepDistance = CreateDistance(nextSpeed, _precision);
            if (stepDistance.Value <= 0)
                return new TrainResult.Failure(new ErrorTypes.ZeroStepDistanceError());

            if (stepDistance.Value >= remainingDistance.Value)
            {
                totalTime += _precision;
                Speed = nextSpeed;
                remainingDistance = Distance.Create();
                break;
            }

            remainingDistance -= stepDistance;
            totalTime += _precision;
            Speed = nextSpeed;
        }

        return new TrainResult.SuccessWithTimeOutput(totalTime);
    }

    public TrainResult Stop(Time stopDuration)
    {
        _acceleration = Acceleration.Create();
        return new TrainResult.SuccessWithTimeOutput(stopDuration);
    }

    private Distance CreateDistance(Speed speed, Time right)
        => Distance.Create(speed.Value * right.Value);

    private Acceleration CreateAceleration(Force force, Weight right)
        => Acceleration.Create(force.Value / right.Value);
}
