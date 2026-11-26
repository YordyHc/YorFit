using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class AuditoriaConfig : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> builder)
    {
        builder.ToTable("auditoria");

        builder.Property(auditoria => auditoria.Id)
            .HasColumnName("id_auditoria");

        builder.Property(auditoria => auditoria.IdUsuario)
            .HasColumnName("id_usuario");

        builder.Property(auditoria => auditoria.Accion)
            .HasColumnName("accion")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(auditoria => auditoria.Entidad)
            .HasColumnName("entidad")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(auditoria => auditoria.IdRegistro)
            .HasColumnName("id_registro");

        builder.Property(auditoria => auditoria.Detalle)
            .HasColumnName("detalle")
            .HasColumnType("jsonb");

        builder.Property(auditoria => auditoria.FechaHora)
            .HasColumnName("fecha_hora")
            .IsRequired();

        builder.Property(auditoria => auditoria.DireccionIp)
            .HasColumnName("direccion_ip")
            .HasColumnType("inet");

        builder.HasIndex(auditoria => auditoria.IdUsuario);
        builder.HasIndex(auditoria => auditoria.Entidad);
        builder.HasIndex(auditoria => auditoria.IdRegistro);
        builder.HasIndex(auditoria => auditoria.FechaHora);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(auditoria => auditoria.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
