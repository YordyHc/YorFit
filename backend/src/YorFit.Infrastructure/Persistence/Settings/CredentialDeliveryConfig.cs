using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class CredentialDeliveryConfig : IEntityTypeConfiguration<CredentialDelivery>
{
    public void Configure(EntityTypeBuilder<CredentialDelivery> builder)
    {
        builder.ToTable("envio_credencial");

        builder.Property(envio => envio.Id)
            .HasColumnName("id_envio");

        builder.Property(envio => envio.IdUsuario)
            .HasColumnName("id_usuario")
            .IsRequired();

        builder.Property(envio => envio.Canal)
            .HasColumnName("canal")
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(envio => envio.Estado)
            .HasColumnName("estado")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(envio => envio.Intentos)
            .HasColumnName("intentos")
            .IsRequired();

        builder.Property(envio => envio.FechaIntento)
            .HasColumnName("fecha_intento")
            .IsRequired();

        builder.Property(envio => envio.FechaEnvio)
            .HasColumnName("fecha_envio");

        builder.Property(envio => envio.CodigoError)
            .HasColumnName("codigo_error")
            .HasMaxLength(100);

        builder.HasIndex(envio => envio.IdUsuario);
        builder.HasIndex(envio => envio.Estado);
        builder.HasIndex(envio => envio.FechaIntento);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(envio => envio.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
