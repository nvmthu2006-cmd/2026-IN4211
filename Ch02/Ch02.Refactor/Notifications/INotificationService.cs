namespace EduHub.Ch02.Notifications;

/// <summary>Abstraction cho dịch vụ gửi thông báo.</summary>
public interface INotificationService
{
    void Send(string recipient, string message);
}
