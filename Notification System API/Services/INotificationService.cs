namespace Notification_System_API.Services;

using Models;

public interface INotificationService
{
    public List<Notification> GetNotifications();
    public Notification? GetNotificationById(int id);
    public void CreateNotification(Notification notification);
    public void DeleteNotification(int id);
    public void MarkNotificationAsRead(int id);
}