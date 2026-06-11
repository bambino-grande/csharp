using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.ValueObject;

namespace MessageDistributionSystem.Models.Users;

public sealed class User
{
    public string Name { get; }

    private readonly Dictionary<Message, UserMessage> _inbox;

    public IReadOnlyCollection<UserMessage> Messages => _inbox.Values;

    public User(ValueText name)
    {
        Name = name.Value;
        _inbox = new Dictionary<Message, UserMessage>();
    }

    public void Receive(Message message)
    {
        _inbox[message] = new UserMessage(message);
    }

    public OperationResult MarkAsRead(Message message)
    {
        if (_inbox.TryGetValue(message, out UserMessage? userMessage))
            return userMessage.MarkAsRead();

        return new OperationResult.MessageNotFound();
    }
}