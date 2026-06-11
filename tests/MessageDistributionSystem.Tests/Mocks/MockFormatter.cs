using MessageDistributionSystem.Models.Formatters;

namespace MessageDistributionSystem.Tests.Mocks;

public sealed class MockFormatter : IFormatter
{
    public string? Title { get; private set; }

    public string? Body { get; private set; }

    public void WriteTitle(string title)
    {
        Title = title;
    }

    public void WriteBody(string body)
    {
        Body = body;
    }
}