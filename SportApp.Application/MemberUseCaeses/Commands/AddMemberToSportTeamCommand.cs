using SportApp.Application.Exceptions;

namespace SportApp.Application.MemberUseCaeses.Commands
{
    public sealed record AddMemberToSportTeamCommand(Guid MemberId, Guid SportTeamId)
    : IRequest<Member>;

    public class AddMemberToSportTeamCommandHandler(IUnitOfWork unitOfWork)
      : IRequestHandler<AddMemberToSportTeamCommand, Member>
    {
        public async Task<Member> Handle(AddMemberToSportTeamCommand request,
            CancellationToken cancellationToken)
        {
            var sportTeam = await unitOfWork
                .SportTeamRepository
                .GetByIdAsync(request.SportTeamId, cancellationToken);

            var member = await unitOfWork
                .MemberRepository
                .GetByIdAsync(request.MemberId, cancellationToken);

            if (sportTeam is null || member is null)
            {
                throw new EntityNotFoundException("Can't Add Member To Sport Team!");
            }

            member.AddToSportTeam(request.SportTeamId);

            await unitOfWork.MemberRepository.UpdateAsync(member, cancellationToken);
            await unitOfWork.SaveAllAsync();

            return member;
        }
    }
}
