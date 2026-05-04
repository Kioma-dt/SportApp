
using SportApp.Persistense.Data;

namespace SportApp.Persistense.Repository
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly SportDbContext _dbContext;
        private readonly Lazy<IRepository<SportTeam>> _sportTeamRepository;
        private readonly Lazy<IRepository<Member>> _memberRepository;

        public EfUnitOfWork(SportDbContext dbContext)
        {
            _dbContext = dbContext;
            _sportTeamRepository = new Lazy<IRepository<SportTeam>>(() 
                => new EfRepository<SportTeam>(_dbContext));
            _memberRepository = new Lazy<IRepository<Member>>(()
                => new EfRepository<Member>(_dbContext));
        }

        public IRepository<SportTeam> SportTeamRepository => _sportTeamRepository.Value;

        public IRepository<Member> MemberRepository => _memberRepository.Value;

        public async Task CreateDataBaseAsync()
            => await _dbContext.Database.EnsureCreatedAsync();

        public async  Task DeleteDataBaseAsync()
            => await _dbContext.Database.EnsureDeletedAsync();

        public async Task SaveAllAsync()
            => await _dbContext.SaveChangesAsync(); 
    }
}
