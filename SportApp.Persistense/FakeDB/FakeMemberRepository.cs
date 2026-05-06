using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace SportApp.Persistense.FakeDB
{
    public class FakeMemberRepository : IRepository<Member>
    {
        List<Member> _members;
        public FakeMemberRepository()
        {
            _members = new List<Member>();
            int k = 1;
            for (int i = 1; i <= 2; i++)
                for (int j = 0; j < 10; j++)
                {
                    var member = new Member($"Member #{k++}",
                        Random.Shared.Next(10),
                        new MemberInfo(DateTime.Now.AddYears(-Random.Shared.Next(30)),
                            (uint)Random.Shared.Next(50)));
                    member.AddToSportTeam(i == 1
                        ? new Guid("00000000-0000-0000-0000-000000000001")
                        : new Guid("00000000-0000-0000-0000-000000000002"));

                    _members.Add(member);
                }
        }

        public async Task<IReadOnlyList<Member>> ListAsync(Expression<Func<Member, bool>> filter, 
            CancellationToken cancellationToken = default, 
            params Expression<Func<Member, object>>[]? includesProperties)
        {
            var data = _members.AsQueryable();
            return await data.Where(filter).ToListAsync();
        }
        public List<Member> Members => _members; 

        public async Task<IReadOnlyList<Member>> ListAllAsync(CancellationToken cancellationToken = default)
        {
            var data = _members.AsQueryable();
            return await data.ToListAsync();
        }


        public Task AddAsync(Member entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(Member entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> filter, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default, params Expression<Func<Member, object>>[]? includesProperties)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Member entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
