using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportApp.Application.MemberUseCaeses.Commands
{
    public sealed record CreateMemberCommand(string Name,
        int Score,
        DateTime DateOfBirth,
        uint GamesPlayed,
        Guid? SportTeamId)
    : IRequest<Member>;

    public class CreateSportTeamCommandHandler(IUnitOfWork unitOfWork)
       : IRequestHandler<CreateMemberCommand, Member>
    {
        public async Task<Member> Handle(CreateMemberCommand request,
            CancellationToken cancellationToken)
        {
            var member = new Member(request.Name,
                request.Score,
                new MemberInfo(
                    request.DateOfBirth,
                    request.GamesPlayed));

            if (request.SportTeamId is not null)
            {
                member.AddToSportTeam(request.SportTeamId.Value);
            }

            await unitOfWork.MemberRepository.AddAsync(member, cancellationToken);
            await unitOfWork.SaveAllAsync();

            return member;
        }
    }
}
