namespace MessageDistributionSystem.Models.Notifications;

public class SoundNotification : INotificationSystem
{
    public void Notify()
    {
        Console.Beep();
    }
}