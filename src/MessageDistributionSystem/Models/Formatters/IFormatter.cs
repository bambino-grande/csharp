namespace MessageDistributionSystem.Models.Formatters;

public interface IFormatter
{
    void WriteTitle(string title);

    void WriteBody(string body);
}