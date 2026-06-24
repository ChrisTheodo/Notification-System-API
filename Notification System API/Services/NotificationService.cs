namespace Notification_System_API.Services;

using Models;

public static class NotificationService
{
    private static readonly List<Notification> _notifications = new();
    private static int _nextId = 1;

    public static List<Notification> GetNotifications()
    {
        return _notifications;
    }

    public static Notification? GetNotificationById(int id)
    {
        return _notifications.FirstOrDefault(n => n.Id == id);
    }

    public static void CreateNotification(Notification notification)
    {
        notification.Id = _nextId++;
        _notifications.Add(notification);
    }

    public static void DeleteNotification(int id)
    {
        var notification = GetNotificationById(id) ?? throw new KeyNotFoundException();
        _notifications.Remove(notification);
    }

    public static void MarkNotificationAsRead(int id)
    {
        var notification = GetNotificationById(id) ?? throw new KeyNotFoundException();
        notification.IsRead = true;
    }
    
    
}