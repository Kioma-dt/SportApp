using SportApp.UI.Pages;

namespace SportApp.UI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MemberDetailsPage),
                typeof(MemberDetailsPage));
            Routing.RegisterRoute(nameof(CreateSportTeamPage),
                typeof(CreateSportTeamPage));
            Routing.RegisterRoute(nameof(CreateMemberPage),
                typeof(CreateMemberPage));
        }
    }
}
