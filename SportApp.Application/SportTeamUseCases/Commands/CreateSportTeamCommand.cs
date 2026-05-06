using SportApp.Application.SportTeamUseCases.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportApp.Application.SportTeamUseCases.Commands
{

    public sealed record CreateSportTeamCommand(string Name,
        bool IsPorffesional,
        double rating) 
    : IRequest<SportTeam>;

    public class CreateSportTeamCommandHandler(IUnitOfWork unitOfWork)
       : IRequestHandler<CreateSportTeamCommand, SportTeam>
    {
        public async Task<SportTeam> Handle(CreateSportTeamCommand request, 
            CancellationToken cancellationToken)
        {
            var sportTeam = new SportTeam(request.Name,
                request.IsPorffesional,
                request.rating);

            await unitOfWork.SportTeamRepository.AddAsync(sportTeam, cancellationToken);
            await unitOfWork.SaveAllAsync();

            return sportTeam;
        }
    }
}
