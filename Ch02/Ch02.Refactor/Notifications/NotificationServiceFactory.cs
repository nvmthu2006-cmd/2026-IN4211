namespace EduHub.Ch02.Notifications;

/// <summary>Factory tạo dịch vụ thông báo tương ứng với NotificationChannel.</summary>
public sealed class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Email => new EmailNotificationService(),
            NotificationChannel.Sms => new SmsNotificationService(),
            NotificationChannel.Slack => new SlackNotificationService(),
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel")
        };
    }
}
