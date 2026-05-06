using SportApp.Application.Exceptions;
using SportApp.Application.SportTeamUseCases.Commands;

namespace SportApp.Application.MemberUseCaeses.Commands
{
    public sealed record UpdateMemberCommand(Guid Id,
        string Name,
        int Score,
        DateTime DateOfBirth,
        uint GamesPlayed)
    : IRequest<Member>;

    public class UpdateMemberCommandHandler(IUnitOfWork unitOfWork)
     : IRequestHandler<UpdateMemberCommand, Member>
    {
        public async Task<Member> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await unitOfWork
                .MemberRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (member is null)
            {
                throw new EntityNotFoundException("Can't Update Member!");
            }

            member.Name = request.Name;
            member.ChangeScore(request.Score);
            member.ChangeInfo(new MemberInfo(request.DateOfBirth, request.GamesPlayed));

            await unitOfWork
                .MemberRepository
                .UpdateAsync(member, cancellationToken);

            await unitOfWork.SaveAllAsync();

            return member;
        }
    }
}
