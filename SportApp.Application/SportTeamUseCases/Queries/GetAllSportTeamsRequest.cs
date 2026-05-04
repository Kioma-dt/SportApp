using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportApp.Application.SportTeamUseCases.Queries
{
    public sealed record GetAllSportTeamsRequest() : IRequest<IEnumerable<SportTeam>>;
    public class GetAllSportTeamsRequestHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<GetAllSportTeamsRequest, IEnumerable<SportTeam>>
    {
        public async Task<IEnumerable<SportTeam>> Handle(GetAllSportTeamsRequest request,
            CancellationToken cancellationToken)
        {
            return await unitOfWork
                .SportTeamRepository
                .ListAllAsync(cancellationToken);
        }
    }

}
