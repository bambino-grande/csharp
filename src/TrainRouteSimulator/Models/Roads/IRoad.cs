using TrainRouteSimulator.Models.Results;

namespace TrainRouteSimulator.Models.Roads;

public interface IRoad
{
    RoadResult Pass(Train train);
}
