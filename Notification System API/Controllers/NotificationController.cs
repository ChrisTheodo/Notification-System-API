namespace Notification_System_API.Controllers;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]

public class NotificationController : ControllerBase
{
    public NotificationController()
    {
        
    }
    
    [HttpGet]
    public ActionResult<List<Notification>> GetAll()
    {
        return NotificationService.GetNotifications();
    }

    [HttpGet("{id}")]
    public ActionResult<Notification> GetById(int id)
    {
        var n = NotificationService.GetNotificationById(id);

        if (n is null) return NotFound();
        return n;
    }

    [HttpPost]
    public ActionResult<Notification> Create(Notification notification)
    {
        NotificationService.CreateNotification(notification);
        return CreatedAtAction(nameof(GetById), new { id=notification.Id }, notification);
    }

    [HttpPut("{id}/read")]
    public ActionResult ReadNotification(int id)
    {
        var n = NotificationService.GetNotificationById(id);

        if (n is null) return NotFound();
        
        NotificationService.MarkNotificationAsRead(id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteNotification(int id)
    {
        var n = NotificationService.GetNotificationById(id);

        if (n is null) return NotFound();
        
        NotificationService.DeleteNotification(id);
        return NoContent();
    }
    
}