namespace EduHub.Ch02.Notifications;

/// <summary>Tạo dịch vụ thông báo theo kênh được yêu cầu.</summary>
public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}
