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
    public async Task Handle_CreaPersonaUsuarioYSocioEnUnaOperacion()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var branch = Branch.Crear(
            "Sede UTC",
            "UTC",
            "Etc/UTC",
            Address.Crear("Street 1", null, "District", "Province", null, "Country"),
            Phone.Crear("5551234567", "+1"));
        var role = Role.Crear(RoleNames.Socio, "Socio del gimnasio");
        var plan = MembershipPlan.Crear(
            branch.Id,
            "Mensual",
            1,
            MembershipPlan.UnidadMeses,
            Money.Crear(100m, "PEN"));
        Person? savedPerson = null;
        User? savedUser = null;
        Member? savedMember = null;
        Membership? savedMembership = null;
        var memberRepository = new Mock<IMemberRepository>();
        memberRepository
            .Setup(repository => repository.ExisteCodigoSocio("SOC-100", null))
            .ReturnsAsync(false);
        memberRepository
            .Setup(repository => repository.AgregarRegistroCompleto(
                It.IsAny<Person>(),
                It.IsAny<User>(),
                It.IsAny<Member>(),
                It.IsAny<Membership>(),
                It.IsAny<IReadOnlyCollection<MembershipPromotion>>()))
            .Callback<Person, User, Member, Membership, IReadOnlyCollection<MembershipPromotion>>(
                (person, user, member, membership, _) =>
                {
                    savedPerson = person;
                    savedUser = user;
                    savedMember = member;
                    savedMembership = membership;
                })
            .Returns(Task.CompletedTask);

        var branchRepository = new Mock<IBranchRepository>();
        branchRepository.Setup(repository => repository.ObtenerPorId(branch.Id)).ReturnsAsync(branch);
        var roleRepository = new Mock<IRoleRepository>();
        roleRepository.Setup(repository => repository.ObtenerPorNombre(RoleNames.Socio)).ReturnsAsync(role);
        var userRepository = new Mock<IUserRepository>();
        userRepository.Setup(repository => repository.ExisteNombreUsuario("socio100", null)).ReturnsAsync(false);
        userRepository.Setup(repository => repository.ExisteEmail("socio@example.com", null)).ReturnsAsync(false);
        var planRepository = new Mock<IMembershipPlanRepository>();
        planRepository.Setup(repository => repository.ObtenerPorId(plan.Id)).ReturnsAsync(plan);
        var promotionRepository = new Mock<IPromotionRepository>();
        var membershipRepository = new Mock<IMembershipRepository>();
        var membershipBuilder = new MembershipBuilder(
            planRepository.Object,
            branchRepository.Object,
            promotionRepository.Object,
            membershipRepository.Object);

        var useCase = new CreateMemberUseCase(
            memberRepository.Object,
            userRepository.Object,
            branchRepository.Object,
            roleRepository.Object,
            membershipBuilder);

        var memberId = await useCase.Handle(new CreateMemberCommand(
            "Juan",
            "Perez",
            IdentityDocumentType.Dni,
            "12345678",
            "+51",
            "999999999",
            "Av. Principal 123",
            null,
            "Lima",
            "Lima",
            null,
            "Peru",
            new DateOnly(1995, 5, 10),
            branch.Id,
            "socio100",
            "socio@example.com",
            "hashed-password",
            true,
            "SOC-100",
            today,
            plan.Id,
            Array.Empty<Guid>()));

        Assert.NotNull(savedPerson);
        Assert.NotNull(savedUser);
        Assert.NotNull(savedMember);
        Assert.NotNull(savedMembership);
        Assert.Equal(memberId, savedMember!.Id);
        Assert.Equal(savedPerson!.Id, savedUser!.IdPersona);
        Assert.Equal(savedPerson.Id, savedMember.IdPersona);
        Assert.Equal(role.Id, savedUser.IdRol);
        Assert.Equal(savedMember.Id, savedMembership!.IdSocio);
        memberRepository.Verify(repository => repository.AgregarRegistroCompleto(
            It.IsAny<Person>(),
            It.IsAny<User>(),
            It.IsAny<Member>(),
            It.IsAny<Membership>(),
            It.IsAny<IReadOnlyCollection<MembershipPromotion>>()), Times.Once);
    }
}
