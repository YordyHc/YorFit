using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Commands.ChangePromotionStatus;

public sealed record ChangePromotionStatusCommand(Guid Id, bool Activo) : IRequest;
