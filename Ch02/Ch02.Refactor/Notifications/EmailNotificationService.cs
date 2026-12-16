namespace EduHub.Ch02.Notifications;

/// <summary>Dịch vụ mô phỏng gửi email.</summary>
public sealed class EmailNotificationService : INotificationService
{
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[EMAIL] To: {recipient} | {message}");
    }
}
