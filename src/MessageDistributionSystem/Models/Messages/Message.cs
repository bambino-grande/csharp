using MessageDistributionSystem.Models.ValueObject;

namespace MessageDistributionSystem.Models.Messages;

public class Message
{
    public string Title { get; }

    public string Body { get; }

    public ImportanceLevel Importance { get; private set; }

    public Message(ValueText title, ValueText body, ImportanceLevel importance)
    {
        Title = title.Value;
        Body = body.Value;
        Importance = importance;
    }
}