using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class MembershipPlanConfig : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> builder)
    {
        builder.ToTable("plan", table =>
        {
            table.HasCheckConstraint("ck_plan_duracion_valor", "duracion_valor > 0");
            table.HasCheckConstraint("ck_plan_unidad_duracion", "unidad_duracion IN ('DIAS', 'SEMANAS', 'MESES')");
            table.HasCheckConstraint("ck_plan_precio", "precio >= 0 AND char_length(moneda_precio) = 3");
            table.HasCheckConstraint("ck_plan_estado", "estado IN ('ACTIVO', 'INACTIVO')");
        });

        builder.Property(plan => plan.Id).HasColumnName("id_plan");
        builder.Property(plan => plan.IdSede).HasColumnName("id_sede").IsRequired();
        builder.Property(plan => plan.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
        builder.Property(plan => plan.DuracionValor).HasColumnName("duracion_valor").IsRequired();
        builder.Property(plan => plan.UnidadDuracion).HasColumnName("unidad_duracion").HasMaxLength(10).IsRequired();
        builder.ComplexProperty(plan => plan.Precio, precio =>
        {
            precio.Property(money => money.Amount)
                .HasColumnName("precio")
                .HasPrecision(12, 2)
                .IsRequired();

            precio.Property(money => money.Currency)
                .HasColumnName("moneda_precio")
                .HasMaxLength(3)
                .IsRequired();
        });
        builder.Property(plan => plan.Estado).HasColumnName("estado").HasMaxLength(15).IsRequired();

        builder.HasIndex(plan => plan.IdSede);
        builder.HasIndex(plan => plan.Estado);

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(plan => plan.IdSede)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
