using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Archivers;

public class InMemoryArchiver : IMessageArchiver
{
    private readonly List<Message> _messages;

    public IReadOnlyCollection<Message> Stored
        => _messages;

    public InMemoryArchiver()
    {
        _messages = new List<Message>();
    }

    public void Save(Message message)
    {
        _messages.Add(message);
    }
}