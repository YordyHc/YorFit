using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Memberships;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.Members.Commands.CreateMember;

public class CreateMemberUseCase(
    IMemberRepository repository,
    MembershipBuilder membershipBuilder)
    : IRequestHandler<CreateMemberCommand, Guid>
{
    public async Task<Guid> Handle(CreateMemberCommand command)
    {
        var codigoSocio = command.CodigoSocio?.Trim();
        if (string.IsNullOrWhiteSpace(codigoSocio))
            throw new BusinessRuleException("El código de socio es obligatorio.");

        if (await repository.ExisteCodigoSocio(codigoSocio))
            throw new BusinessRuleException($"Ya existe un socio con el código: {codigoSocio}");

        var member = Member.Crear(command.IdPersona, codigoSocio, command.FechaIngreso);
        var (membership, promotions) = await membershipBuilder.Crear(
            member,
            command.IdPlan,
            null,
            command.FechaInicio,
            command.IdPromociones);
        await repository.AgregarConMembresia(member, membership, promotions);
        return member.Id;
    }
}
