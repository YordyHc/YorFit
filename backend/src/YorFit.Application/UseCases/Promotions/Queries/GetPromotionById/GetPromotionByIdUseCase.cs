using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Queries.GetPromotionById;

public sealed class GetPromotionByIdUseCase(IPromotionRepository repository)
    : IRequestHandler<GetPromotionByIdQuery, PromotionDto>
{
    public async Task<PromotionDto> Handle(GetPromotionByIdQuery query)
    {
        var promotion = await repository.ObtenerPorId(query.Id)
            ?? throw new NotFoundException();

        return PromotionMapping.ToDto(promotion);
    }
}
