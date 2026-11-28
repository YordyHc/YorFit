using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal sealed class TokenRevocationRepository(ApplicationDbContext context) : ITokenRevocationRepository
{
    public Task<bool> IsRevokedAsync(string tokenId) =>
        context.RevokedJwtTokens
            .AsNoTracking()
            .AnyAsync(token => token.TokenId == tokenId);

    public async Task RevokeAsync(string tokenId, DateTimeOffset expiresAt)
    {
        await context.RevokedJwtTokens
            .Where(token => token.ExpiresAt <= DateTimeOffset.UtcNow)
            .ExecuteDeleteAsync();

        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO token_revocado (id_token, fecha_expiracion) VALUES ({tokenId}, {expiresAt.ToUniversalTime()}) ON CONFLICT (id_token) DO NOTHING");
    }
}
