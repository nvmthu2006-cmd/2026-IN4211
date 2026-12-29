namespace EduHub.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ClubId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public DateTime JoinedAt { get; private set; } = DateTime.UtcNow;

    private Member() { }

    public static Member Create(Guid clubId, string fullName, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return new Member
        {
            ClubId = clubId,
            FullName = fullName.Trim(),
            Email = email.Trim()
        };
    }
}