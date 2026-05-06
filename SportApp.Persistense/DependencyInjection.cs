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
                DbContextOptions options)
        {
            services.AddPersistence()
            .AddSingleton(
                    new SportDbContext((DbContextOptions<SportDbContext>)options));
            return services;
        }

    }
}
