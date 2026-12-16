namespace EduHub.Ch02.Domain;

/// <summary>
/// Đại diện cho sự kiện của câu lạc bộ.
/// </summary>
public class Event
{
    public Guid Id { get; set; }
    public Guid ClubId { get; set; }
    public required string Title { get; set; }
    public DateTime Date { get; set; }

    public HashSet<Guid> RegisteredMemberIds { get; } = new();

    public HashSet<Guid> CheckedInMemberIds { get; } = new();

    /// <summary>
    /// Đăng ký thành viên tham gia sự kiện.
    /// Trả về false nếu thành viên đã đăng ký trước đó.
    /// </summary>
    public bool Register(Guid memberId)
    {
        return RegisteredMemberIds.Add(memberId);
    }

    /// <summary>
    /// Điểm danh thành viên đã đăng ký sự kiện.
    /// </summary>
    public void CheckIn(Guid memberId)
    {
        if (!RegisteredMemberIds.Contains(memberId))
        {
            throw new InvalidOperationException(
                "Member has not registered");
        }

        CheckedInMemberIds.Add(memberId);
    }

    /// <summary>
    /// Tính tỷ lệ điểm danh trên số lượng đăng ký.
    /// </summary>
    public double AttendanceRate
    {
        get
        {
            if (RegisteredMemberIds.Count == 0)
                return 0;

            return (double)CheckedInMemberIds.Count /
                   RegisteredMemberIds.Count;
        }
    }
}