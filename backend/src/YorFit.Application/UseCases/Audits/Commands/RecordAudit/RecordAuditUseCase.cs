using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.Audits.Commands.RecordAudit;

public class RecordAuditUseCase(IAuditRepository repository)
    : IRequestHandler<RecordAuditCommand, Guid>
{
    public async Task<Guid> Handle(RecordAuditCommand command)
    {
        var auditoria = Audit.Registrar(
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
