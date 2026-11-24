namespace NotificationApi.Services;
public class EmailService : INotificationService
{
    public void Send(string message)
    {
        Console.WriteLine($"EMAIL: {message}");
    }
}