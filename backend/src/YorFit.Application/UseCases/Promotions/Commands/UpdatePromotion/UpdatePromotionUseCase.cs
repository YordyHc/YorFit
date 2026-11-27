using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Commands.UpdatePromotion;

public sealed class UpdatePromotionUseCase(
    IPromotionRepository promotionRepository,
    IMembershipPlanRepository planRepository) : IRequestHandler<UpdatePromotionCommand>
{
    public async Task Handle(UpdatePromotionCommand command)
    {
        var current = await promotionRepository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        var promotion = current.Promotion;
        PromotionCommandFactory.Actualizar(
            promotion,
            command.Nombre,
            command.TipoDescuento,
            command.ValorDescuento,
            command.MonedaDescuento,
            command.FechaInicio,
            command.FechaFin);

        var links = await PromotionCommandFactory.CrearEnlacesPlanes(
            promotion, command.IdPlanes, planRepository);

        await promotionRepository.Actualizar(promotion, links);
    }
}
