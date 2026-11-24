namespace NotificationApi.Services;
public class PushNotificationService : INotificationService
{
    public void Send(string message)
    {
        Console.WriteLine($"PUSH: {message}");
    }
}