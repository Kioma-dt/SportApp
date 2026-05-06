using SportApp.Application.Exceptions;

namespace SportApp.Application.SportTeamUseCases.Commands
{
    public sealed record UpdateSportTeamCommand(Guid id,
        string name,
        bool isProffesional,
        double rating)
    : IRequest<SportTeam>;

    public class UpdateSportTeamCommandHandler(IUnitOfWork unitOfWork)
     : IRequestHandler<UpdateSportTeamCommand, SportTeam>
    {
        public async Task<SportTeam> Handle(UpdateSportTeamCommand request, CancellationToken cancellationToken)
        {
            var sportTeam = await unitOfWork
                .SportTeamRepository
                .GetByIdAsync(request.id, cancellationToken);

            if (sportTeam is null)
            {
                throw new EntityNotFoundException("Can't Update Sport Team!");
            }

            sportTeam.Name = request.name;
            sportTeam.ChangeIsProffessional(request.isProffesional);
            sportTeam.ChangeRating(request.rating);

            await unitOfWork
                .SportTeamRepository
                .UpdateAsync(sportTeam, cancellationToken);

            await unitOfWork.SaveAllAsync();

            return sportTeam;
        }
    }
}
