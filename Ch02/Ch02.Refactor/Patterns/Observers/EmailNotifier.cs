using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Observer gửi email cho thành viên khi sự kiện mới được tạo.</summary>
public sealed class EmailNotifier : IEventObserver
{
    private readonly IMemberRepository _members;
    private readonly INotificationServiceFactory _notificationFactory;

    public EmailNotifier(
        IMemberRepository members,
        INotificationServiceFactory notificationFactory)
    {
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _notificationFactory = notificationFactory ?? throw new ArgumentNullException(nameof(notificationFactory));
    }

    public void OnEventCreated(Event ev, Club club)
    {
        var emailService = _notificationFactory.Create(NotificationChannel.Email);

        foreach (var member in _members.GetByClub(club.Id))
        {
            emailService.Send(
                member.Email,
                $"New event '{ev.Title}' at {club.Name} on {ev.Date:dd/MM/yyyy}");
        }
    }
}
