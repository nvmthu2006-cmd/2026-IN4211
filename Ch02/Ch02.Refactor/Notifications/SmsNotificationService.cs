namespace EduHub.Ch02.Notifications;

/// <summary>Dịch vụ mô phỏng gửi SMS.</summary>
public sealed class SmsNotificationService : INotificationService
{
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[SMS] To: {recipient} | {message}");
    }
}
