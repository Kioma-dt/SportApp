namespace SportApp.Domain.Entities
{
    public class Member : Entity
    {
        public Member() { }

        public Member(string name, int score, MemberInfo info)
        {
            Name = name;
            Score = score;
            Info = info;
        }

        public string? Name { get; set; }
        public int Score { get; private set; }
        public MemberInfo? Info { get; private set; }
        public Guid? SportTeamId { get; private set; }
        public SportTeam? SportTeam { get; private set; }

        public void ChangeScore(int score)
        {
            if (score < 0)
            {
                return;
            }

            Score = score;  
        }

        public void ChangeInfo(MemberInfo info)
        {
            Info = info;
        }

        public void AddToSportTeam(Guid sportTeamId)
        {
            SportTeamId = sportTeamId;
        }

        public void LeaveTeam()
        {
            SportTeamId = null;
            SportTeam = null;
        }
    }
}
