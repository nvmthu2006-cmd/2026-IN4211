using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_ReturnsCreatedClub()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("Tech Club", "Software engineering club");

        var result = await handler.HandleAsync(command);

        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateClub_WithEmptyName_ThrowsArgumentException()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("", "Description");

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateClub_WithTooLongName_ThrowsArgumentException()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var longName = new string('A', 51);
        var command = new CreateClubCommand(longName, "Description");

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task GetClubById_WhenIdExists_ReturnsCorrectClub()
    {
        var club = Club.Create("Music Club", "Campus music community");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        Assert.NotNull(result);
        Assert.Equal(club.Id, result!.Id);
    }

    [Fact]
    public async Task GetClubById_WhenIdDoesNotExist_ReturnsNull()
    {
        var id = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        var result = await handler.HandleAsync(new GetClubByIdQuery(id));

        Assert.Null(result);
    }
}