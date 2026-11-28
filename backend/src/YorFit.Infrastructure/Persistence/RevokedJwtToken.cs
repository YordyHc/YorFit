namespace YorFit.Infrastructure.Persistence;

internal sealed class RevokedJwtToken(string tokenId, DateTimeOffset expiresAt)
{
    public string TokenId { get; private set; } = tokenId;
    public DateTimeOffset ExpiresAt { get; private set; } = expiresAt;
}
