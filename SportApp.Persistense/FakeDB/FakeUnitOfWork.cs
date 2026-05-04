namespace SportApp.Persistense.FakeDB
{
    public class FakeUnitOfWork : IUnitOfWork
    {
        FakeSportTeamRepository _sportTeamRepository;

        FakeMemberRepository _memberTeamRepository;

        public FakeUnitOfWork()
        {
            _sportTeamRepository = new FakeSportTeamRepository();
            _memberTeamRepository = new FakeMemberRepository();

            _sportTeamRepository.AddMembers(_memberTeamRepository.Members);
        }

        public IRepository<SportTeam> SportTeamRepository => _sportTeamRepository;

        public IRepository<Member> MemberRepository => _memberTeamRepository;

        public Task CreateDataBaseAsync()
        {
           return Task.CompletedTask;
        }

        public Task DeleteDataBaseAsync()
        {
            return Task.CompletedTask;
        }

        public Task SaveAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}
