using MessageDistributionSystem.Logger;

namespace MessageDistributionSystem.Tests.Mocks;

public sealed class MockLogger : ILogger
{
    public int CallCounter { get; private set; }

    public void Log(string message)
        => CallCounter++;
}