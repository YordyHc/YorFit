using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace YorFit.Infrastructure.Persistence.Settings;

internal sealed class RevokedJwtTokenConfig : IEntityTypeConfiguration<RevokedJwtToken>
{
    public void Configure(EntityTypeBuilder<RevokedJwtToken> builder)
    {
        builder.ToTable("token_revocado");

        builder.HasKey(token => token.TokenId);

        builder.Property(token => token.TokenId)
            .HasColumnName("id_token")
            .HasMaxLength(32)
            .ValueGeneratedNever();

        builder.Property(token => token.ExpiresAt)
            .HasColumnName("fecha_expiracion")
            .IsRequired();

        builder.HasIndex(token => token.ExpiresAt);
    }
}
