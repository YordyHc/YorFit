namespace YorFit.Application.Contracts;

public interface ITokenRevocationRepository
{
    Task<bool> IsRevokedAsync(string tokenId);
    Task RevokeAsync(string tokenId, DateTimeOffset expiresAt);
}
