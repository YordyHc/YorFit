using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Settings;

public class PromotionPlanConfig : IEntityTypeConfiguration<PromotionPlan>
{
    public void Configure(EntityTypeBuilder<PromotionPlan> builder)
    {
        builder.ToTable("promocion_plan");

        builder.HasKey(enlace => new { enlace.IdPromocion, enlace.IdPlan });

        builder.Property(enlace => enlace.IdPromocion).HasColumnName("id_promocion");
        builder.Property(enlace => enlace.IdPlan).HasColumnName("id_plan");

        builder.HasIndex(enlace => enlace.IdPlan);

        builder.HasOne<Promotion>()
            .WithMany()
            .HasForeignKey(enlace => enlace.IdPromocion)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<MembershipPlan>()
            .WithMany()
            .HasForeignKey(enlace => enlace.IdPlan)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
