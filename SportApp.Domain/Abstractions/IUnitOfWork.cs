using SportApp.Domain.Entities;

namespace SportApp.Domain.Abstractions
{
    public interface IUnitOfWork
    {
        IRepository<SportTeam> SportTeamRepository { get; }
        IRepository<Member> MemberRepository { get; }
        Task SaveAllAsync();
        public Task DeleteDataBaseAsync();
        public Task CreateDataBaseAsync();

    }
}
