namespace SportApp.Domain.Entities
{
    public class SportTeam : Entity
    {
        private List<Member> _members = new();
        public SportTeam() { }

        public SportTeam(string? name, bool isProfessional, double rating)
        {
            Name = name;
            IsProfessional = isProfessional;
            Rating = rating;
        }

        public string? Name { get; set; }
        public bool IsProfessional { get; private set; }
        public double Rating { get; private set; }
        public  IReadOnlyList<Member> Members { get => _members.AsReadOnly();}

        public void AddMember(Member member) 
        {
            _members.Add(member);
        }

        public void ChangeIsProffessional(bool isProffessional)
        {
            IsProfessional = isProffessional;
        }

        public void ChangeRating(double rating) 
        {
            if (rating < 0 || rating > 10)
            {
                return;
            }

            Rating = rating;
        }
    }
}
