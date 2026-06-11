namespace MessageDistributionSystem.Models.Notifications;

public class TextNotification : INotificationSystem
{
    private readonly string _notification;

    public TextNotification(string notification)
    {
        _notification = notification;
    }

    public void Notify()
    {
        Console.WriteLine(_notification);
    }
}