using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class PromotionConfig : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("promocion", table =>
        {
            table.HasCheckConstraint("ck_promocion_tipo_valor", "(tipo_descuento = 'PORCENTAJE' AND valor_descuento > 0 AND valor_descuento <= 100 AND moneda_descuento IS NULL) OR (tipo_descuento = 'MONTO_FIJO' AND valor_descuento > 0 AND char_length(moneda_descuento) = 3)");
            table.HasCheckConstraint("ck_promocion_vigencia", "fecha_fin >= fecha_inicio");
            table.HasCheckConstraint("ck_promocion_estado", "estado IN ('ACTIVO', 'INACTIVO')");
        });

        builder.Property(promocion => promocion.Id).HasColumnName("id_promocion");
        builder.Property(promocion => promocion.IdSede).HasColumnName("id_sede").IsRequired();
        builder.Property(promocion => promocion.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(promocion => promocion.TipoDescuento).HasColumnName("tipo_descuento").HasMaxLength(15).IsRequired();
        builder.Property(promocion => promocion.ValorDescuento).HasColumnName("valor_descuento").HasPrecision(12, 2).IsRequired();
        builder.Property(promocion => promocion.MonedaDescuento).HasColumnName("moneda_descuento").HasMaxLength(3);
        builder.Ignore(promocion => promocion.MontoFijo);
        builder.Property(promocion => promocion.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date").IsRequired();
        builder.Property(promocion => promocion.FechaFin).HasColumnName("fecha_fin").HasColumnType("date").IsRequired();
        builder.Property(promocion => promocion.Estado).HasColumnName("estado").HasMaxLength(15).IsRequired();
        builder.Property(promocion => promocion.CreadoPor).HasColumnName("creado_por").IsRequired();

        builder.HasIndex(promocion => promocion.IdSede);
        builder.HasIndex(promocion => promocion.CreadoPor);
        builder.HasIndex(promocion => new { promocion.Estado, promocion.FechaInicio, promocion.FechaFin });

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(promocion => promocion.IdSede)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(promocion => promocion.CreadoPor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
