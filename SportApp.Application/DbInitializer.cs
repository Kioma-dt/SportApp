using Microsoft.Extensions.DependencyInjection;
using SportApp.Domain.Entities;

namespace SportApp.Application
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider services)
        {
            var unitOfWork = services.GetRequiredService<IUnitOfWork>();

            await unitOfWork.DeleteDataBaseAsync();
            await unitOfWork.CreateDataBaseAsync();

            var sportTeam = new SportTeam("GazMyas", true, 10);
            sportTeam.Id = new Guid("00000000-0000-0000-0000-000000000001");
            
            await unitOfWork.SportTeamRepository.AddAsync(sportTeam);

            sportTeam = new SportTeam("SPCM", false, 5.5);
            sportTeam.Id = new Guid("00000000-0000-0000-0000-000000000002");
            await unitOfWork.SportTeamRepository.AddAsync(sportTeam);

            await unitOfWork.SaveAllAsync();

            int k = 1;
            for (int i = 1; i <= 2; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    var member = new Member($"Member #{k++}",
                        Random.Shared.Next(10),
                        new MemberInfo(DateTime.Now.AddYears(-Random.Shared.Next(30)),
                            (uint)Random.Shared.Next(50)));

                    await unitOfWork.MemberRepository.AddAsync(member);

                    var team = await unitOfWork.SportTeamRepository.GetByIdAsync(i == 1
                        ? new Guid("00000000-0000-0000-0000-000000000001")
                        : new Guid("00000000-0000-0000-0000-000000000002"));

                    team?.AddMember(member);
                    await unitOfWork.SaveAllAsync();
                }
            }
        }
    }
}
