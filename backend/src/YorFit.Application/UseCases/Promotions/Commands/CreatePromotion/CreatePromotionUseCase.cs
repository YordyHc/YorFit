using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Commands.CreatePromotion;

public sealed class CreatePromotionUseCase(
    IPromotionRepository promotionRepository,
    IMembershipPlanRepository planRepository,
    IBranchRepository branchRepository,
    IUserRepository userRepository) : IRequestHandler<CreatePromotionCommand, Guid>
{
    public async Task<Guid> Handle(CreatePromotionCommand command)
    {
        if (await branchRepository.ObtenerPorId(command.IdSede) is null ||
            await userRepository.ObtenerPorId(command.CreadoPor) is null)
            throw new NotFoundException();

        var promotion = PromotionCommandFactory.Crear(
            command.IdSede,
            command.Nombre,
            command.TipoDescuento,
            command.ValorDescuento,
            command.MonedaDescuento,
            command.FechaInicio,
            command.FechaFin,
            command.CreadoPor);

        var links = await PromotionCommandFactory.CrearEnlacesPlanes(
            promotion, command.IdPlanes, planRepository);

        await promotionRepository.Agregar(promotion, links);
        return promotion.Id;
    }
}
