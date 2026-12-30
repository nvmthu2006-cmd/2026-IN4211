using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler loginHandler, RefreshCommandHandler refreshHandler, ManualClock clock, string email)
        CreateSut()
    {
        var account = TestAccounts.Member();
        var clock = new ManualClock(DateTimeOffset.UtcNow);
        var store = new InMemoryRefreshTokenStore();

        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        accounts.Setup(a => a.FindByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("Pass1234", account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.ExpiresInSeconds).Returns(3600);
        tokens.Setup(t => t.RefreshTokenDays).Returns(7);
        tokens.SetupSequence(t => t.GenerateAccessToken(account))
            .Returns("jwt-1")
            .Returns("jwt-2")
            .Returns("jwt-3");

        var loginHandler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);
        var refreshHandler = new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock);

        return (loginHandler, refreshHandler, clock, account.Email);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        // Arrange
        var (login, refresh, _, email) = CreateSut();
        var first = await login.HandleAsync(new LoginCommand(email, "Pass1234"));

        // Act
        var second = await refresh.HandleAsync(new RefreshCommand(first.RefreshToken));

        // Assert
        Assert.NotEqual(first.RefreshToken, second.RefreshToken);
        Assert.False(string.IsNullOrWhiteSpace(second.RefreshToken));
        Assert.Equal("jwt-2", second.AccessToken);

        // Dùng lại token A ngay sẽ bị từ chối vì đã bị thu hồi
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(first.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        // Arrange
        var (login, refresh, _, email) = CreateSut();
        var first = await login.HandleAsync(new LoginCommand(email, "Pass1234"));
        var second = await refresh.HandleAsync(new RefreshCommand(first.RefreshToken));

        // Act & Assert: dùng lại token cũ A => ném UnauthorizedAccessException và thu hồi cả phiên
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(first.RefreshToken)));

        // Token mới B cũng bị thu hồi theo cả phiên
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(second.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        // Arrange
        var (login, refresh, clock, email) = CreateSut();
        var first = await login.HandleAsync(new LoginCommand(email, "Pass1234"));

        // Act: đẩy đồng hồ vượt quá hạn 7 ngày của refresh token
        clock.Advance(TimeSpan.FromDays(8));

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(first.RefreshToken)));
    }
}