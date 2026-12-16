using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

namespace Ch02.Refactor.Tests.Patterns;

/// <summary>Unit tests minh họa hoạt động của bốn Design Patterns.</summary>
public class PatternTests
{
    private sealed class FakeLogger : IAppLogger
    {
        public List<string> Messages { get; } = new();
        public void Info(string message) => Messages.Add(message);
    }

    private sealed class SpyObserver : IEventObserver
    {
        public int Calls { get; private set; }
        public void OnEventCreated(Event ev, Club club) => Calls++;
    }

    [Fact]
    public void Factory_Create_EmailChannel_ReturnsEmailService()
    {
        // Arrange
        var factory = new NotificationServiceFactory();

        // Act
        var service = factory.Create(NotificationChannel.Email);

        // Assert
        Assert.IsType<EmailNotificationService>(service);
    }

    [Fact]
    public void Factory_Create_SmsChannel_ReturnsSmsService()
    {
        // Arrange
        var factory = new NotificationServiceFactory();

        // Act
        var service = factory.Create(NotificationChannel.Sms);

        // Assert
        Assert.IsType<SmsNotificationService>(service);
    }

    [Fact]
    public void Decorator_AddClub_LogsAndDelegatesToInnerRepository()
    {
        // Arrange
        var logger = new FakeLogger();
        var inner = new InMemoryClubRepository();
        IClubRepository repository = new LoggingClubRepository(inner, logger);
        var club = Club.Create("Tech Club", "Test");

        // Act
        repository.Add(club);

        // Assert
        Assert.Contains(logger.Messages, message => message.Contains("Add club: Tech Club"));
        Assert.Same(club, inner.GetById(club.Id));
    }

    [Fact]
    public void Strategy_Render_ConsoleStrategy_ContainsClubName()
    {
        // Arrange
        IReadOnlyList<ClubStat> stats = new[]
        {
            new ClubStat("Tech Club", 2, 1, 2, 1)
        };

        // Act
        string report = new ConsoleReportStrategy().Render(stats);

        // Assert
        Assert.Contains("Tech Club", report);
        Assert.Contains("Checked-in", report);
    }

    [Fact]
    public void Strategy_Render_CsvStrategy_ReturnsCsvHeaderAndRow()
    {
        // Arrange
        IReadOnlyList<ClubStat> stats = new[]
        {
            new ClubStat("Tech Club", 2, 1, 2, 1)
        };

        // Act
        string report = new CsvReportStrategy().Render(stats);

        // Assert
        Assert.Contains("Club,Members,Events,Registered,CheckedIn", report);
        Assert.Contains("\"Tech Club\",2,1,2,1", report);
    }

    [Fact]
    public void Observer_CreateEvent_NotifiesSubscribedObserver()
    {
        // Arrange
        var clubs = new InMemoryClubRepository();
        var members = new InMemoryMemberRepository();
        var events = new InMemoryEventRepository();
        var club = Club.Create("Tech Club", "Test");
        clubs.Add(club);
        var service = new EventService(clubs, members, events);
        var observer = new SpyObserver();
        service.Subscribe(observer);

        // Act
        service.CreateEvent(club.Id, "Workshop", DateTime.Now.AddDays(7));

        // Assert
        Assert.Equal(1, observer.Calls);
    }

    [Fact]
    public void Observer_Unsubscribe_DoesNotNotifyObserver()
    {
        // Arrange
        var clubs = new InMemoryClubRepository();
        var members = new InMemoryMemberRepository();
        var events = new InMemoryEventRepository();
        var club = Club.Create("Tech Club", "Test");
        clubs.Add(club);
        var service = new EventService(clubs, members, events);
        var observer = new SpyObserver();
        service.Subscribe(observer);
        service.Unsubscribe(observer);

        // Act
        service.CreateEvent(club.Id, "Workshop", DateTime.Now.AddDays(7));

        // Assert
        Assert.Equal(0, observer.Calls);
    }
}
