using System;
using System.Linq.Expressions;

namespace SportApp.Persistense.FakeDB
{
    public class FakeSportTeamRepository : IRepository<SportTeam>
    {
        List<SportTeam> _teams;
        public FakeSportTeamRepository()
        {
            _teams = new List<SportTeam>();

            var sportTeam = new SportTeam("GazMyas", true, 10);
            sportTeam.Id = new Guid("00000000-0000-0000-0000-000000000001");
            _teams.Add(sportTeam);

            sportTeam = new SportTeam("SPCM", false, 5.5);
            sportTeam.Id = new Guid("00000000-0000-0000-0000-000000000002");
            _teams.Add(sportTeam);
        }

        public void AddMembers(List<Member> members)
        {
            foreach (var member in members)
            {
                if(member.SportTeamId == _teams[0].Id)
                {
                    _teams[0].AddMember(member);
                }
                else if (member.SportTeamId == _teams[1].Id)
                {
                    _teams[1].AddMember(member);
                }
            }
        }

        public async Task<IReadOnlyList<SportTeam>> ListAllAsync(CancellationToken cancellationToken = default)
        {
            return await Task.Run(() => _teams);
        }

        public Task<SportTeam?> GetByIdAsync(Guid id,
            CancellationToken cancellationToken = default,
            params Expression<Func<SportTeam, object>>[]? includesProperties)
        {
            return Task.Run(() => _teams.FirstOrDefault(t => t.Id == id));
        }

        public Task AddAsync(SportTeam entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(SportTeam entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<SportTeam?> FirstOrDefaultAsync(Expression<Func<SportTeam, bool>> filter, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<SportTeam>> ListAsync(Expression<Func<SportTeam, bool>> filter, CancellationToken cancellationToken = default, params Expression<Func<SportTeam, object>>[]? includesProperties)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(SportTeam entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
