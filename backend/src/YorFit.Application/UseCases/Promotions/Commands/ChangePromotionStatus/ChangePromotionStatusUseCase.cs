using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Commands.ChangePromotionStatus;

public sealed class ChangePromotionStatusUseCase(IPromotionRepository repository)
    : IRequestHandler<ChangePromotionStatusCommand>
{
    public async Task Handle(ChangePromotionStatusCommand command)
    {
        var item = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        if (command.Activo)
            item.Promotion.Activar();
        else
            item.Promotion.Desactivar();

        await repository.Actualizar(item.Promotion);
    }
}
