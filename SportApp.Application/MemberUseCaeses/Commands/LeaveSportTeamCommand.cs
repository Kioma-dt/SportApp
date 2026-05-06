using SportApp.Application.Exceptions;

namespace SportApp.Application.MemberUseCaeses.Commands
{
    public sealed record LeaveSportTeamCommand(Guid MemberId)
    : IRequest<Member>;

    public class LeaveSportTeamCommandHandler(IUnitOfWork unitOfWork)
      : IRequestHandler<LeaveSportTeamCommand, Member>
    {
        public async Task<Member> Handle(LeaveSportTeamCommand request,
            CancellationToken cancellationToken)
        {

            var member = await unitOfWork
                .MemberRepository
                .GetByIdAsync(request.MemberId, cancellationToken);

            if (member is null)
            {
                throw new EntityNotFoundException("Can't Add Member To Sport Team!");
            }

            member.LeaveTeam();

            await unitOfWork.MemberRepository.UpdateAsync(member, cancellationToken);
            await unitOfWork.SaveAllAsync();

            return member;
        }
    }
}