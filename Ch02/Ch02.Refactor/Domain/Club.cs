namespace EduHub.Ch02.Domain;

/// <summary>
/// Đại diện cho câu lạc bộ sinh viên.
/// </summary>
public class Club
{
    public const int MaxMembers = 50;
    public const int MaxNameLength = 100;

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

    /// <summary>
    /// Tạo câu lạc bộ mới và kiểm tra tên hợp lệ.
    /// </summary>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Club name is required");

        if (name.Length > MaxNameLength)
            throw new ArgumentException("Club name too long");

        return new Club
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description
        };
    }

    /// <summary>
    /// Kiểm tra câu lạc bộ còn chỗ nhận thành viên hay không.
    /// </summary>
    public bool HasRoom(int currentMemberCount)
    {
        return currentMemberCount < MaxMembers;
    }
}