using Moq;
using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Members.Commands.CreateMember;
using YorFit.Application.UseCases.Memberships;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class CreateMemberUseCaseTests
{
    [Fact]
    public async Task Handle_CreaSocioYMembresiaActivaEnUnaOperacion()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var branch = Branch.Crear(
            "Sede UTC",
            "UTC",
            "Etc/UTC",
            Address.Crear("Street 1", null, "District", "Province", null, "Country"),
            Phone.Crear("5551234567", "+1"));
        var plan = MembershipPlan.Crear(
            branch.Id,
            "Mensual",
            1,
            MembershipPlan.UnidadMeses,
            Money.Crear(100m, "PEN"));
        Member? savedMember = null;
        Membership? savedMembership = null;
        var memberRepository = new Mock<IMemberRepository>();
        memberRepository
            .Setup(repository => repository.ExisteCodigoSocio("SOC-100", null))
            .ReturnsAsync(false);
        memberRepository
            .Setup(repository => repository.AgregarConMembresia(
                It.IsAny<Member>(),
                It.IsAny<Membership>(),
                It.IsAny<IReadOnlyCollection<MembershipPromotion>>()))
            .Callback<Member, Membership, IReadOnlyCollection<MembershipPromotion>>(
                (member, membership, _) =>
                {
                    savedMember = member;
                    savedMembership = membership;
                })
            .Returns(Task.CompletedTask);

        var planRepository = new Mock<IMembershipPlanRepository>();
        planRepository.Setup(repository => repository.ObtenerPorId(plan.Id)).ReturnsAsync(plan);
        var branchRepository = new Mock<IBranchRepository>();
        branchRepository.Setup(repository => repository.ObtenerPorId(branch.Id)).ReturnsAsync(branch);
        var promotionRepository = new Mock<IPromotionRepository>();
        var membershipRepository = new Mock<IMembershipRepository>();
        var membershipBuilder = new MembershipBuilder(
            planRepository.Object,
            branchRepository.Object,
            promotionRepository.Object,
            membershipRepository.Object);
        var useCase = new CreateMemberUseCase(memberRepository.Object, membershipBuilder);

        var memberId = await useCase.Handle(new CreateMemberCommand(
            Guid.NewGuid(),
            "SOC-100",
            today,
            plan.Id,
            today,
            Array.Empty<Guid>()));

        Assert.NotNull(savedMember);
        Assert.NotNull(savedMembership);
        Assert.Equal(memberId, savedMember!.Id);
        Assert.Equal(savedMember.Id, savedMembership!.IdSocio);
        Assert.Equal(Membership.EstadoActiva, savedMembership.Estado);
        memberRepository.Verify(repository => repository.AgregarConMembresia(
            It.IsAny<Member>(),
            It.IsAny<Membership>(),
            It.IsAny<IReadOnlyCollection<MembershipPromotion>>()), Times.Once);
    }
}
