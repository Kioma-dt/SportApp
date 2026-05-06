using SportApp.UI.Pages;
using SportApp.UI.ViewModels;

namespace SportApp.UI
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterPages(this IServiceCollection services)
        {
            services.AddSingleton<SportTeamsPage>()
                .AddTransient<MemberDetailsPage>()
                .AddTransient<CreateSportTeamPage>()
                .AddTransient<CreateMemberPage>();
            
            return services;
        }

        public static IServiceCollection RegisterViewModels(this IServiceCollection services)
        {
            services.AddSingleton<SportTeamsViewModel>()
                .AddTransient<MemberDetailsViewModel>()
                .AddTransient<CreateSportTeamViewModel>()
                .AddTransient<CreateMemberViewModel>();
            return services;
        }

    }
}
