using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EduHub.Application.CheckIns;
using Microsoft.Extensions.Configuration;

namespace EduHub.Infrastructure.Auth;

/// <summary>
/// Payload QR = base64url(json{eventId, issuedAt}) + "." + base64url(HMAC-SHA256).
/// Sống 15 phút. Ký bằng QrSettings:Secret (nếu không có thì dùng JwtSettings:Secret).
/// </summary>
public class QrTokenService(IConfiguration config, TimeProvider clock) : IQrTokenService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private readonly string _secret =
        config["QrSettings:Secret"]
        ?? config["JwtSettings:Secret"]
        ?? throw new InvalidOperationException("Thiếu QrSettings:Secret hoặc JwtSettings:Secret.");

    private sealed record Body(Guid EventId, long IssuedAt);

    public QrPayload Generate(Guid eventId)
    {
        // TODO 4.1: issued = clock.GetUtcNow(); tạo JSON { eventId, issuedAt (giây Unix) }
        var issued = clock.GetUtcNow();
        var json = JsonSerializer.SerializeToUtf8Bytes(new Body(eventId, issued.ToUnixTimeSeconds()));

        // TODO 4.2: body = base64url(JSON); chữ ký = HMACSHA256(secret, body); payload = body + "." + chữ ký
        var body = Base64Url.EncodeToString(json);
        var signature = Base64Url.EncodeToString(Sign(body));

        // TODO 4.3: trả QrPayload(payload, issued + Lifetime)
        return new QrPayload($"{body}.{signature}", issued.UtcDateTime.Add(Lifetime));
    }

    public QrValidation Validate(string payload, out Guid eventId)
    {
        eventId = Guid.Empty;
        if (string.IsNullOrWhiteSpace(payload))
            return QrValidation.Invalid;

        // TODO 4.4: tách payload thành 2 phần; sai định dạng => QrValidation.Invalid
        var parts = payload.Split('.');
        if (parts.Length != 2)
            return QrValidation.Invalid;

        try
        {
            // TODO 4.5: kiểm tra CHỮ KÝ trước (CryptographicOperations.FixedTimeEquals); sai => Invalid
            var signature = Base64Url.DecodeFromChars(parts[1]);
            if (!CryptographicOperations.FixedTimeEquals(Sign(parts[0]), signature))
                return QrValidation.Invalid;

            // TODO 4.6: đọc eventId + issuedAt; quá 15 phút => QrValidation.Expired; còn hạn => Valid
            var json = Base64Url.DecodeFromChars(parts[0]);
            var body = JsonSerializer.Deserialize<Body>(json);
            if (body is null)
                return QrValidation.Invalid;

            eventId = body.EventId;
            var expires = DateTimeOffset.FromUnixTimeSeconds(body.IssuedAt).Add(Lifetime);
            return clock.GetUtcNow() > expires ? QrValidation.Expired : QrValidation.Valid;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            return QrValidation.Invalid;
        }
    }

    private byte[] Sign(string data) => HMACSHA256.HashData(
        Encoding.UTF8.GetBytes(_secret),
        Encoding.UTF8.GetBytes(data));
}
