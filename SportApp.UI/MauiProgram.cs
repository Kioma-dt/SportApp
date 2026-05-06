using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SportApp.Application;
using SportApp.Persistense;
using SportApp.Persistense.Data;
using System.Reflection;

namespace SportApp.UI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            string settingsStream = "SportApp.UI.appsettings.json";

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            var a = Assembly.GetExecutingAssembly();
            using var stream = a.GetManifestResourceStream(settingsStream);
            builder.Configuration.AddJsonStream(stream);

            var optionsBuilder = new DbContextOptionsBuilder<SportDbContext>();
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseMySql(
                 connectionString,
                 new MySqlServerVersion(new Version(8, 0, 34))
             );

            builder.Services
                .AddApplication()
                .AddPersistence(optionsBuilder.Options)                
                .RegisterPages()
                .RegisterViewModels();

            DbInitializer.Initialize(builder.Services.BuildServiceProvider())
                .Wait();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
