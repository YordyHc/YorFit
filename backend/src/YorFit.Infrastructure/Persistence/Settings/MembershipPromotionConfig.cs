using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class MembershipPromotionConfig : IEntityTypeConfiguration<MembershipPromotion>
{
    public void Configure(EntityTypeBuilder<MembershipPromotion> builder)
    {
        builder.ToTable("membresia_promocion", table =>
        {
            table.HasCheckConstraint("ck_membresia_promocion_descuento", "descuento_aplicado > 0 AND char_length(moneda_descuento_aplicado) = 3");
        });

        builder.HasKey(aplicacion => new { aplicacion.IdMembresia, aplicacion.IdPromocion });

        builder.Property(aplicacion => aplicacion.IdMembresia).HasColumnName("id_membresia");
        builder.Property(aplicacion => aplicacion.IdPromocion).HasColumnName("id_promocion");
        builder.ComplexProperty(aplicacion => aplicacion.DescuentoAplicado, descuento =>
        {
            descuento.Property(money => money.Amount)
                .HasColumnName("descuento_aplicado")
                .HasPrecision(12, 2)
                .IsRequired();

            descuento.Property(money => money.Currency)
                .HasColumnName("moneda_descuento_aplicado")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.HasIndex(aplicacion => aplicacion.IdPromocion);

        builder.HasOne<Membership>()
            .WithMany()
            .HasForeignKey(aplicacion => aplicacion.IdMembresia)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Promotion>()
            .WithMany()
            .HasForeignKey(aplicacion => aplicacion.IdPromocion)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
