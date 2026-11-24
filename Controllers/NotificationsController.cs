using Microsoft.AspNetCore.Mvc;
using NotificationApi.Managers;

namespace NotificationApi.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationManager _manager;

    public NotificationsController(NotificationManager manager)
    {
        _manager = manager;
    }

    [HttpPost]
    public IActionResult Send([FromBody] string message)
    {
        _manager.Notify(message);

        return Ok("Notification sent.");
    }
}