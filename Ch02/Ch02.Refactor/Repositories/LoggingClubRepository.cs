using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

/// <summary>Decorator bổ sung ghi nhật ký cho IClubRepository.</summary>
public sealed class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    /// <summary>Nhận repository gốc và logger qua constructor.</summary>
    public LoggingClubRepository(
        IClubRepository inner,
        IAppLogger logger)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IReadOnlyList<Club> GetAll()
    {
        _logger.Info("Get all clubs");
        return _inner.GetAll();
    }

    public Club? GetById(Guid id)
    {
        _logger.Info($"Get club by ID: {id}");
        return _inner.GetById(id);
    }

    public void Add(Club club)
    {
        _logger.Info($"Add club: {club.Name}");
        _inner.Add(club);
    }
}