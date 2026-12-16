using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>Các nghiệp vụ quản lý câu lạc bộ.</summary>
public interface IClubService
{
    Club CreateClub(string name, string description, string presidentEmail);
    Member AddMemberToClub(Guid clubId, string memberName, string email);
}
