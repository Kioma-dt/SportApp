using SportApp.Application.Exceptions;
using SportApp.Application.SportTeamUseCases.Commands;

namespace SportApp.Application.MemberUseCaeses.Commands
{
    public sealed record DeleteMemberCommand(Guid Id)
    : IRequest<Member>;

    public class DeleteMemberCommandHandler(IUnitOfWork unitOfWork)
      : IRequestHandler<DeleteMemberCommand, Member>
    {
        public async Task<Member> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await unitOfWork
                .MemberRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (member is null)
            {
                throw new EntityNotFoundException("Can't Delete Member!");
            }

            await unitOfWork
                .MemberRepository
                .DeleteAsync(member, cancellationToken);

            await unitOfWork.SaveAllAsync();

            return member;
        }
    }
}
