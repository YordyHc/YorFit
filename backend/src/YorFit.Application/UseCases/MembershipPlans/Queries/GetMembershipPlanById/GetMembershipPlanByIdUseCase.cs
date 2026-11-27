using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.GetMembershipPlanById;

public sealed class GetMembershipPlanByIdUseCase(IMembershipPlanRepository repository)
    : IRequestHandler<GetMembershipPlanByIdQuery, MembershipPlanDto>
{
    public async Task<MembershipPlanDto> Handle(GetMembershipPlanByIdQuery query)
    {
        var plan = await repository.ObtenerPorId(query.Id)
            ?? throw new NotFoundException();

        return MembershipPlanMapping.ToDto(plan);
    }
}
