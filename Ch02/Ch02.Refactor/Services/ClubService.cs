using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Thực hiện nghiệp vụ tạo câu lạc bộ và thêm thành viên.</summary>
public sealed class ClubService : IClubService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IAppLogger _logger;
    private readonly INotificationServiceFactory _notificationFactory;

    public ClubService(
        IClubRepository clubs,
        IMemberRepository members,
        IAppLogger logger,
        INotificationServiceFactory notificationFactory)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _notificationFactory = notificationFactory ?? throw new ArgumentNullException(nameof(notificationFactory));
    }

    public Club CreateClub(string name, string description, string presidentEmail)
    {
        ValidateEmail(presidentEmail);

        var club = Club.Create(name, description);
        _clubs.Add(club);
        _logger.Info($"Club created: {club.Name}");

        _notificationFactory
            .Create(NotificationChannel.Email)
            .Send(presidentEmail, $"Club '{club.Name}' has been created.");

        return club;
    }

    public Member AddMemberToClub(Guid clubId, string memberName, string email)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        if (string.IsNullOrWhiteSpace(memberName))
            throw new ArgumentException("Member name is required", nameof(memberName));

        ValidateEmail(email);

        var currentMembers = _members.GetByClub(clubId);
        if (!club.HasRoom(currentMembers.Count))
            throw new InvalidOperationException($"Club is full (max {Club.MaxMembers} members)");

        if (currentMembers.Any(m => string.Equals(m.Email, email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("This email is already a member of the club");

        var member = new Member
        {
            Id = Guid.NewGuid(),
            Name = memberName.Trim(),
            Email = email.Trim(),
            ClubId = clubId
        };

        _members.Add(member);
        _logger.Info($"Member {member.Name} joined {club.Name}");

        _notificationFactory
            .Create(NotificationChannel.Email)
            .Send(member.Email, $"Welcome to {club.Name}!");

        _notificationFactory
            .Create(NotificationChannel.Slack)
            .Send("club-members", $"{member.Name} joined {club.Name}");

        return member;
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("A valid email is required", nameof(email));
    }
}
