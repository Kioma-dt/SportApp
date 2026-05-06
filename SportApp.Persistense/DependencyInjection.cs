using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportApp.Persistense.Data;
using SportApp.Persistense.FakeDB;
using SportApp.Persistense.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportApp.Persistense
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection
            services)
        {
            services.AddSingleton<IUnitOfWork, EfUnitOfWork>();
            return services;
        }
        public static IServiceCollection AddPersistence(
                this IServiceCollection services,
                DbContextOptions<SportDbContext> options)
        {
            services.AddPersistence()
                .AddDbContext<SportDbContext>(options 
                    => options.UseMySql("server=localhost;database=sport_db;user=root;password=Kioma220;",
                    new MySqlServerVersion(new Version(8, 0, 34))));
            return services;
        }

    }
}
