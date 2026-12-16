using EduHub.Ch02.Domain;

namespace Ch02.Refactor.Tests;

/// <summary>Unit tests cho các hành vi Domain theo mô hình Arrange-Act-Assert.</summary>
public class DomainTests
{
    [Fact]
    public void Club_Create_WithValidName_ReturnsClub()
    {
        // Arrange
        const string name = "Tech Club";

        // Act
        var club = Club.Create(name, "Technology club");

        // Assert
        Assert.Equal(name, club.Name);
        Assert.NotEqual(Guid.Empty, club.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Club_Create_WithEmptyName_ThrowsArgumentException(string name)
    {
        // Arrange
        const string description = "Test club";

        // Act
        var action = () => Club.Create(name, description);

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Club_Create_WithNameLongerThanLimit_ThrowsArgumentException()
    {
        // Arrange
        string name = new('A', Club.MaxNameLength + 1);

        // Act
        var action = () => Club.Create(name, "Test club");

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Theory]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void Club_HasRoom_AtCapacityBoundary_ReturnsExpectedResult(
        int currentMemberCount, bool expected)
    {
        // Arrange
        var club = Club.Create("Tech Club", "Test club");

        // Act
        bool actual = club.HasRoom(currentMemberCount);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Event_Register_NewMember_ReturnsTrue()
    {
        // Arrange
        var ev = CreateEvent();
        Guid memberId = Guid.NewGuid();

        // Act
        bool actual = ev.Register(memberId);

        // Assert
        Assert.True(actual);
        Assert.Contains(memberId, ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_Register_SameMemberTwice_ReturnsFalse()
    {
        // Arrange
        var ev = CreateEvent();
        Guid memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        bool actual = ev.Register(memberId);

        // Assert
        Assert.False(actual);
        Assert.Single(ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        // Arrange
        var ev = CreateEvent();
        Guid memberId = Guid.NewGuid();

        // Act
        var action = () => ev.CheckIn(memberId);

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void Event_CheckIn_RegisteredMember_AddsMemberToCheckedInList()
    {
        // Arrange
        var ev = CreateEvent();
        Guid memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        ev.CheckIn(memberId);

        // Assert
        Assert.Contains(memberId, ev.CheckedInMemberIds);
    }

    private static Event CreateEvent()
    {
        return new Event
        {
            Id = Guid.NewGuid(),
            ClubId = Guid.NewGuid(),
            Title = "Workshop SOLID",
            Date = DateTime.Now.AddDays(7)
        };
    }
}
