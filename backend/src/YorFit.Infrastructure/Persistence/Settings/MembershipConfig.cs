using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class MembershipConfig : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("membresia", table =>
        {
            table.HasCheckConstraint("ck_membresia_vigencia", "fecha_fin >= fecha_inicio");
            table.HasCheckConstraint("ck_membresia_importes", "precio_base >= 0 AND descuento_total >= 0 AND descuento_total <= precio_base AND precio_final = precio_base - descuento_total AND moneda_precio_base = moneda_descuento_total AND moneda_precio_base = moneda_precio_final AND char_length(moneda_precio_base) = 3");
            table.HasCheckConstraint("ck_membresia_estado", "estado IN ('PENDIENTE', 'ACTIVA', 'VENCIDA', 'CANCELADA')");
        });

        builder.Property(membresia => membresia.Id).HasColumnName("id_membresia");
        builder.Property(membresia => membresia.IdSocio).HasColumnName("id_socio").IsRequired();
        builder.Property(membresia => membresia.IdPlan).HasColumnName("id_plan").IsRequired();
        builder.Property(membresia => membresia.IdMembresiaAnterior).HasColumnName("id_membresia_anterior");
        builder.Property(membresia => membresia.FechaCompra).HasColumnName("fecha_compra").HasColumnType("date").IsRequired();
        builder.Property(membresia => membresia.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date").IsRequired();
        builder.Property(membresia => membresia.FechaFin).HasColumnName("fecha_fin").HasColumnType("date").IsRequired();
        builder.ComplexProperty(membresia => membresia.PrecioBase, precio =>
        {
            precio.Property(money => money.Amount).HasColumnName("precio_base").HasPrecision(12, 2).IsRequired();
            precio.Property(money => money.Currency).HasColumnName("moneda_precio_base").HasMaxLength(3).IsRequired();
        });

        builder.ComplexProperty(membresia => membresia.DescuentoTotal, descuento =>
        {
            descuento.Property(money => money.Amount).HasColumnName("descuento_total").HasPrecision(12, 2).IsRequired();
            descuento.Property(money => money.Currency).HasColumnName("moneda_descuento_total").HasMaxLength(3).IsRequired();
        });

        builder.ComplexProperty(membresia => membresia.PrecioFinal, precio =>
        {
            precio.Property(money => money.Amount).HasColumnName("precio_final").HasPrecision(12, 2).IsRequired();
            precio.Property(money => money.Currency).HasColumnName("moneda_precio_final").HasMaxLength(3).IsRequired();
        });
        builder.Property(membresia => membresia.Estado).HasColumnName("estado").HasMaxLength(20).IsRequired();

        builder.HasIndex(membresia => new { membresia.IdSocio, membresia.FechaInicio });
        builder.HasIndex(membresia => membresia.IdPlan);
        builder.HasIndex(membresia => membresia.IdMembresiaAnterior);
        builder.HasIndex(membresia => membresia.Estado);

        builder.HasOne<Member>()
            .WithMany()
            .HasForeignKey(membresia => membresia.IdSocio)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<MembershipPlan>()
            .WithMany()
            .HasForeignKey(membresia => membresia.IdPlan)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Membership>()
            .WithMany()
            .HasForeignKey(membresia => membresia.IdMembresiaAnterior)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
