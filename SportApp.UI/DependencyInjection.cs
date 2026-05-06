using SportApp.UI.Pages;
using SportApp.UI.ViewModels;

namespace SportApp.UI
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterPages(this IServiceCollection services)
        {
            services.AddSingleton<SportTeamsPage>()
                .AddTransient<MemberDetailsPage>();
            return services;
        }

        public static IServiceCollection RegisterViewModels(this IServiceCollection services)
        {
            services.AddSingleton<SportTeamsViewModel>()
                .AddTransient<MemberDetailsViewModel>();
            return services;
        }

    }
}
