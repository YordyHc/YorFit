using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.Auditorias.Commands.RegistrarAuditoria;

public class RegistrarAuditoriaUseCase(IAuditoriaRepository repository)
    : IRequestHandler<RegistrarAuditoriaCommand, Guid>
{
    public async Task<Guid> Handle(RegistrarAuditoriaCommand command)
    {
        var auditoria = Auditoria.Registrar(
            command.IdUsuario,
            command.Accion,
            command.Entidad,
            command.IdRegistro,
            command.Detalle,
            command.DireccionIp);

        await repository.Agregar(auditoria);
        return auditoria.Id;
    }
}
