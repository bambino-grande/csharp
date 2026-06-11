using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.Notifications;
using MessageDistributionSystem.Models.ValueObject;

namespace MessageDistributionSystem.Models.Addressee;

public sealed class NotificationAddressee : IAddressee
{
    private readonly IAddressee _innerAddressee;

    public string Notification { get; set; }

    private readonly INotificationSystem _notification;

    private readonly string[] _keywords;

    public NotificationAddressee(IAddressee adressee, INotificationSystem notification, IEnumerable<ValueText> keywords, string notificationText)
    {
        Notification = notificationText;
        _innerAddressee = adressee;
        _notification = notification;
        _keywords = keywords.Select(x => x.Value).ToArray();
    }

    public void Receive(Message message)
    {
        foreach (string keyword in _keywords)
        {
            if (message.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || message.Body.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                _notification.Notify();
            }
        }

        _innerAddressee.Receive(message);
    }
}