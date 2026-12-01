using Moq;
using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Memberships;
using YorFit.Application.UseCases.Memberships.Commands.CreateMembership;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class CreateMembershipUseCaseTests
{
    [Fact]
    public async Task Handle_AplicaPromocionesEnOrden_RedondeaYLimitaAlPrecioBase()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var branch = Branch.Crear(
            "Sede UTC",
            "UTC",
            "Etc/UTC",
            Address.Crear("Street 1", null, "District", "Province", null, "Country"),
            Phone.Crear("5551234567", "+1"));
        var branchId = branch.Id;
        var member = Member.Crear(Guid.NewGuid(), "SOC-100", DateTimeOffset.UtcNow);
        var plan = MembershipPlan.Crear(
            branchId,
            "Mensual",
            1,
            MembershipPlan.UnidadMeses,
            Money.Crear(1.01m, "PEN"));
        var percentage = Promotion.CrearPorcentaje(
            branchId,
            "Porcentaje",
            50m,
            today.AddDays(-1),
            today.AddDays(1),
            Guid.NewGuid());
        var fixedAmount = Promotion.CrearMontoFijo(
            branchId,
            "Monto",
            Money.Crear(5m, "PEN"),
            today.AddDays(-1),
            today.AddDays(1),
            Guid.NewGuid());

        var memberRepository = new Mock<IMemberRepository>();
        memberRepository
            .Setup(repository => repository.ObtenerPorId(member.Id))
            .ReturnsAsync(member);

        var planRepository = new Mock<IMembershipPlanRepository>();
        planRepository
            .Setup(repository => repository.ObtenerPorId(plan.Id))
            .ReturnsAsync(plan);

        var branchRepository = new Mock<IBranchRepository>();
        branchRepository
            .Setup(repository => repository.ObtenerPorId(branch.Id))
            .ReturnsAsync(branch);

        var promotionRepository = new Mock<IPromotionRepository>();
        promotionRepository
            .Setup(repository => repository.ObtenerPorId(percentage.Id))
            .ReturnsAsync(new PromotionWithPlans(percentage, new[] { plan.Id }));
        promotionRepository
            .Setup(repository => repository.ObtenerPorId(fixedAmount.Id))
            .ReturnsAsync(new PromotionWithPlans(fixedAmount, new[] { plan.Id }));

        Membership? savedMembership = null;
        IReadOnlyCollection<MembershipPromotion>? savedPromotions = null;
        var membershipRepository = new Mock<IMembershipRepository>();
        membershipRepository
            .Setup(repository => repository.Agregar(
                It.IsAny<Membership>(),
                It.IsAny<IReadOnlyCollection<MembershipPromotion>>()))
            .Callback<Membership, IReadOnlyCollection<MembershipPromotion>>(
                (membership, promotions) =>
                {
                    savedMembership = membership;
                    savedPromotions = promotions;
                })
            .Returns(Task.CompletedTask);

        var membershipBuilder = new MembershipBuilder(
            planRepository.Object,
            branchRepository.Object,
            promotionRepository.Object,
            membershipRepository.Object);
        var useCase = new CreateMembershipUseCase(
            memberRepository.Object,
            membershipRepository.Object,
            membershipBuilder);

        await useCase.Handle(new CreateMembershipCommand(
            member.Id,
            plan.Id,
            null,
            today,
            new[] { percentage.Id, fixedAmount.Id }));

        Assert.NotNull(savedMembership);
        Assert.Equal(today, savedMembership!.FechaCompra);
        Assert.Equal(Membership.EstadoActiva, savedMembership.Estado);
        Assert.Equal(0m, savedMembership.PrecioFinal.Amount);
        Assert.NotNull(savedPromotions);
        Assert.Equal(new[] { 0.51m, 0.50m }, savedPromotions!.Select(item => item.DescuentoAplicado.Amount));
        membershipRepository.Verify(repository => repository.Agregar(
            It.IsAny<Membership>(),
            It.IsAny<IReadOnlyCollection<MembershipPromotion>>()), Times.Once);
    }
}
