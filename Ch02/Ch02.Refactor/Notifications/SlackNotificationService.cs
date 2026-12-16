namespace EduHub.Ch02.Notifications;

/// <summary>Dịch vụ mô phỏng gửi thông báo Slack.</summary>
public sealed class SlackNotificationService : INotificationService
{
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[SLACK] To: {recipient} | {message}");
    }
}
