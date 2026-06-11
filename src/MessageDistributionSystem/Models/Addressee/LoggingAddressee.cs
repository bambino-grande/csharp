using MessageDistributionSystem.Logger;
using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Addressee;

public sealed class LoggingAddressee : IAddressee
{
    private readonly ILogger _logger;
    private readonly IAddressee _innerAdressee;

    public LoggingAddressee(ILogger logger, IAddressee addressee)
    {
        _logger = logger;
        _innerAdressee = addressee;
    }

    public void Receive(Message message)
    {
        _logger.Log($"Incoming: '{message.Title}' [{message.Importance}]");
        _innerAdressee.Receive(message);
    }
}