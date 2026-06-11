using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Users;

public sealed class UserMessage
{
    public Message Message { get; }

    public MessageStatus Status { get; private set; }

    public UserMessage(Message message)
    {
        Message = message;
        Status = MessageStatus.Unread;
    }

    public OperationResult MarkAsRead()
    {
        if (Status == MessageStatus.Unread)
        {
            Status = MessageStatus.Read;
            return new OperationResult.Success();
        }

        return new OperationResult.MessageIsAlreadyRead();
    }
}