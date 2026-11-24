using NotificationApi.Services;
namespace NotificationApi.Managers;
public class NotificationManager
{
    private readonly IEnumerable<INotificationService> _services;
    public NotificationManager (IEnumerable<INotificationService> services) 
    {
        _services = services;
    }
    public void Notify(string message)
    {
        foreach (var service in _services)
        {
            service.Send(message);
        }
    }
}