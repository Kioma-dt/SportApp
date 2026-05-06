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
        }
    }
}
