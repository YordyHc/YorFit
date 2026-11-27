using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Queries.GetPromotionById;

public sealed record GetPromotionByIdQuery(Guid Id) : IRequest<PromotionDto>;
