using Microsoft.EntityFrameworkCore;
using YorFit.Domain.Entities;
using YorFit.Infrastructure.Persistence;

namespace YorFit.Tests;

public class MembershipPersistenceModelTests
{
    [Fact]
    public void Model_MapsNewTablesAndExistingUuidForeignKeys()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=YorFit;Username=postgres;Password=postgres")
            .Options;

        using var context = new ApplicationDbContext(options);
        var model = context.Model;

        Assert.Equal("plan", model.FindEntityType(typeof(MembershipPlan))!.GetTableName());
        Assert.Equal("promocion", model.FindEntityType(typeof(Promotion))!.GetTableName());
        Assert.Equal("membresia", model.FindEntityType(typeof(Membership))!.GetTableName());
        Assert.Equal("promocion_plan", model.FindEntityType(typeof(PromotionPlan))!.GetTableName());
        Assert.Equal("membresia_promocion", model.FindEntityType(typeof(MembershipPromotion))!.GetTableName());

        var branchTimeZone = model.FindEntityType(typeof(Branch))!
            .FindProperty(nameof(Branch.ZonaHoraria))!;
        Assert.Equal("zona_horaria", branchTimeZone.GetColumnName());
        Assert.False(branchTimeZone.IsNullable);

        var promotionPlanKey = model.FindEntityType(typeof(PromotionPlan))!.FindPrimaryKey()!;
        Assert.Equal(
            new[] { nameof(PromotionPlan.IdPromocion), nameof(PromotionPlan.IdPlan) },
            promotionPlanKey.Properties.Select(property => property.Name));

        var membershipPromotionKey = model.FindEntityType(typeof(MembershipPromotion))!.FindPrimaryKey()!;
        Assert.Equal(
            new[] { nameof(MembershipPromotion.IdMembresia), nameof(MembershipPromotion.IdPromocion) },
            membershipPromotionKey.Properties.Select(property => property.Name));

        var planBranchForeignKey = model.FindEntityType(typeof(MembershipPlan))!
            .GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Branch));
        Assert.Equal("Branchs", planBranchForeignKey.PrincipalEntityType.GetTableName());

        var membershipMemberForeignKey = model.FindEntityType(typeof(Membership))!
            .GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Member));
        Assert.Equal("Members", membershipMemberForeignKey.PrincipalEntityType.GetTableName());
    }
}
