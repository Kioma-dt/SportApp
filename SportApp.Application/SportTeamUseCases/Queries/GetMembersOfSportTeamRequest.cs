namespace SportApp.Application.SportTeamUseCases.Queries
{
    public sealed record GetMembersOfSportTeamRequest(Guid id) : IRequest<IEnumerable<Member>>;

    public class GetMembersOfSportTeamHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetMembersOfSportTeamRequest, IEnumerable<Member>>
    {
        public async Task<IEnumerable<Member>> Handle(GetMembersOfSportTeamRequest request,
            CancellationToken cancellationToken)
        {
            var sportTeam = await unitOfWork
                .SportTeamRepository
                .GetByIdAsync(request.id,
                    cancellationToken,
                    t => t.Members);

            return sportTeam?.Members ?? new List<Member>();
        }
    }
}
