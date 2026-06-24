namespace Notification_System_API.Models;

public class Notification
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Body { get; set; }
    public DateTime Date { get; set; }
    public bool IsRead { get; set; }
    
}