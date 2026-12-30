using EduHub.Application.CheckIns;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EduHub.Tests.CheckIns;

public class QrTokenServiceTests
{
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

    private QrTokenService CreateService(string secret = "super-secret-qr-key-32-bytes-minimum!!")
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["QrSettings:Secret"] = secret
            })
            .Build();

        return new QrTokenService(config, _clock);
    }

    [Fact]
    public void Validate_FreshToken_IsValidAndReturnsEventId()
    {
        // Arrange
        var service = CreateService();
        var expectedEventId = Guid.NewGuid();
        var qr = service.Generate(expectedEventId);

        // Act
        var status = service.Validate(qr.Payload, out var actualEventId);

        // Assert
        Assert.Equal(QrValidation.Valid, status);
        Assert.Equal(expectedEventId, actualEventId);
    }

    [Fact]
    public void Validate_After15Minutes_IsExpired()
    {
        // Arrange
        var service = CreateService();
        var qr = service.Generate(Guid.NewGuid());

        // Act
        _clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));
        var status = service.Validate(qr.Payload, out _);

        // Assert
        Assert.Equal(QrValidation.Expired, status);
    }

    [Fact]
    public void Validate_TamperedBody_IsInvalid()
    {
        // Arrange
        var service = CreateService();
        var qr1 = service.Generate(Guid.NewGuid());
        var qr2 = service.Generate(Guid.NewGuid());

        var body1 = qr1.Payload.Split('.')[0];
        var sig2 = qr2.Payload.Split('.')[1];
        var forgedPayload = $"{body1}.{sig2}";

        // Act
        var status = service.Validate(forgedPayload, out var eventId);

        // Assert
        Assert.Equal(QrValidation.Invalid, status);
        Assert.Equal(Guid.Empty, eventId);
    }
}