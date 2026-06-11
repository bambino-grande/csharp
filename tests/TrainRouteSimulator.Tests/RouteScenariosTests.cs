using TrainRouteSimulator.Models;
using TrainRouteSimulator.Models.Errors;
using TrainRouteSimulator.Models.Results;
using TrainRouteSimulator.Models.Roads;
using TrainRouteSimulator.Models.ValueObjects;
using Xunit;

namespace TrainRouteSimulator.Tests;

public sealed class RouteScenariosTests
{
    [Fact]
    public void Run_WhenPoweredThenCoastsWithinEndSpeedLimit_ShouldReturnSuccess()
    {
        // arrange
        var step = Time.Create(0.5m);
        Train train = MakeTrain(1000, 20000, 0.5m);
        var routeEndLimit = Speed.Create(6);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(Distance.Create(12m), Force.Create(1000m)),
            new NormalRoad(Distance.Create(30m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Success ok = Assert.IsType<RouteResult.Success>(result);
        Assert.Equal(11, ok.TotalTime.Value);
    }

    [Fact]
    public void Run_WhenEndSpeedExceedsRouteLimit_ShouldReturnEndSpeedExceededFailure()
    {
        // arrange
        var step = Time.Create(0.5m);
        Train train = MakeTrain(1000, 20000, 0.5m);
        var routeEndLimit = Speed.Create(3);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(Distance.Create(30m), Force.Create(9000m)),
            new NormalRoad(Distance.Create(10m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Failure failure = Assert.IsType<RouteResult.Failure>(result);
        Assert.IsType<ErrorTypes.EndSpeedLimitExceededError>(failure.Error);
    }

    [Fact]
    public void Run_WhenStationRespectsLimit_ShouldReturnSuccess()
    {
        // arrange
        var step = Time.Create(0.25m);
        Train train = MakeTrain(1000, 20000, 0.25m);

        var routeEndLimit = Speed.Create(6);
        var stationLimit = Speed.Create(6);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(Distance.Create(8m), Force.Create(2000m)),
            new NormalRoad(Distance.Create(10m)),
            new Station(stationLimit, Time.Create(3m)),
            new NormalRoad(Distance.Create(10m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Success ok = Assert.IsType<RouteResult.Success>(result);
        Assert.Equal(9.75m, ok.TotalTime.Value);
    }

    [Fact]
    public void Run_WhenStationLimitTooLow_ShouldReturnStationSpeedLimitExceededFailure()
    {
        // arrange
        var step = Time.Create(0.5m);
        Train train = MakeTrain(1000, 20000, 0.5m);

        var routeEndLimit = Speed.Create(10);
        var stationLimit = Speed.Create(2);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(Distance.Create(10m), Force.Create(8000m)),
            new Station(stationLimit, Time.Create(2m)),
            new NormalRoad(Distance.Create(10m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Failure failure = Assert.IsType<RouteResult.Failure>(result);
        Assert.IsType<ErrorTypes.StationSpeedLimitExceededError>(failure.Error);
    }

    [Fact]
    public void Run_WhenLaterStationMakesEndSpeedTooHigh_ShouldReturnStationSpeedLimitExceededFailure()
    {
        // arrange
        var step = Time.Create(0.5m);
        Train train = MakeTrain(1000, 20000, 0.5m);

        var routeEndLimit = Speed.Create(5);
        var stationLimit = Speed.Create(8);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(Distance.Create(20m), Force.Create(6000m)),
            new NormalRoad(Distance.Create(10m)),
            new Station(stationLimit, Time.Create(2m)),
            new NormalRoad(Distance.Create(10m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Failure failure = Assert.IsType<RouteResult.Failure>(result);
        Assert.IsType<ErrorTypes.StationSpeedLimitExceededError>(failure.Error);
    }

    [Fact]
    public void Run_WhenMixedPoweredSegmentsStillWithinLimits_ShouldReturnSuccess()
    {
        // arrange
        var step = Time.Create(0.2m);
        Train train = MakeTrain(1000, 20000, 0.2m);

        var routeEndLimit = Speed.Create(6);
        var stationLimit = Speed.Create(6);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(Distance.Create(3m), Force.Create(8000m)),
            new NormalRoad(Distance.Create(1m)),
            new PoweredRoad(Distance.Create(1m), Force.Create(-2000m)),
            new Station(stationLimit, Time.Create(2m)),
            new NormalRoad(Distance.Create(1m)),
            new PoweredRoad(Distance.Create(1.5m), Force.Create(8000m)),
            new NormalRoad(Distance.Create(1m)),
            new PoweredRoad(Distance.Create(1.2m), Force.Create(-8000m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Success ok = Assert.IsType<RouteResult.Success>(result);
        Assert.Equal(4, ok.TotalTime.Value);
    }

    [Fact]
    public void Run_WhenNoPoweredSegmentsAndNoMovement_ShouldReturnNoMovementFailure()
    {
        // arrange
        var step = Time.Create(0.5m);
        Train train = MakeTrain(1000, 20000, 0.5m);
        var routeEndLimit = Speed.Create(10);

        var route = new Route(new List<IRoad>
        {
            new NormalRoad(Distance.Create(5m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Failure failure = Assert.IsType<RouteResult.Failure>(result);
        Assert.IsType<ErrorTypes.TrainCannotMoveError>(failure.Error);
    }

    [Fact]
    public void Run_WhenBrakingTooHardLeadsToNegativeSpeed_ShouldReturnNegativeSpeedFailure()
    {
        // arrange
        var step = Time.Create(1);
        Train train = MakeTrain(1000, 20000, 1);

        var routeEndLimit = Speed.Create(0.5m);
        var x = Distance.Create(8);

        var route = new Route(new List<IRoad>
        {
            new PoweredRoad(x, Force.Create(200m)),
            new PoweredRoad(x, Force.Create(-400m)),
        });

        // act
        RouteResult result = Run(route, train, routeEndLimit, step);

        // assert
        RouteResult.Failure failure = Assert.IsType<RouteResult.Failure>(result);
        Assert.IsType<ErrorTypes.NegativeSpeedError>(failure.Error);
    }

    private static Train MakeTrain(decimal mass, decimal maxForce, decimal step)
    {
        return new Train(Weight.Create(mass), Force.Create(maxForce), Time.Create(step));
    }

    private static RouteResult Run(Route route, Train train, Speed routeEndLimit, Time step)
    {
        return route.Run(train, routeEndLimit);
    }
}