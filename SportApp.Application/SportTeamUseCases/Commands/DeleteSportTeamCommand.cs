using SportApp.Application.Exceptions;

namespace SportApp.Application.SportTeamUseCases.Commands
{
    public sealed record DeleteSportTeamCommand(Guid id)
    : IRequest<SportTeam>;

    public class DeleteSportTeamCommandHandler(IUnitOfWork unitOfWork)
      : IRequestHandler<DeleteSportTeamCommand, SportTeam>
    {
        public async Task<SportTeam> Handle(DeleteSportTeamCommand request, CancellationToken cancellationToken)
        {
            var sportTeam = await unitOfWork
                .SportTeamRepository
                .GetByIdAsync(request.id, cancellationToken);

            if (sportTeam is null)
            {
                throw new EntityNotFoundException("Can't Delete Sport Team!");
            }

            foreach (var members in sportTeam.Members) 
            {
                members.LeaveTeam();
            }

            await unitOfWork
                .SportTeamRepository
                .DeleteAsync(sportTeam, cancellationToken);

            await unitOfWork.SaveAllAsync();

            return sportTeam;
        }
    }
}
