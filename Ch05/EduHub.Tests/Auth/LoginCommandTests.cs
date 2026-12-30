using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        // Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("Pass1234", account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.ExpiresInSeconds).Returns(3600);
        tokens.Setup(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(DateTimeOffset.UtcNow);
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        // Act
        var result = await handler.HandleAsync(new LoginCommand(account.Email, "Pass1234"));

        // Assert
        Assert.Equal("jwt-token", result.AccessToken);
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Equal(3600, result.ExpiresIn);
        var saved = await store.FindByHashAsync(RefreshTokens.Hash(result.RefreshToken));
        Assert.NotNull(saved);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        // Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var tokens = new Mock<ITokenService>();
        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(DateTimeOffset.UtcNow);
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(new LoginCommand(account.Email, "wrong-password")));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        // Arrange
        var hasher = new Argon2PasswordHasher();

        // Act
        var hash1 = hasher.Hash("Secret123!");
        var hash2 = hasher.Hash("Secret123!");

        // Assert
        Assert.True(hasher.Verify("Secret123!", hash1));
        Assert.False(hasher.Verify("WrongPass!", hash1));
        Assert.NotEqual(hash1, hash2); // mỗi lần băm có salt ngẫu nhiên khác nhau
    }
}