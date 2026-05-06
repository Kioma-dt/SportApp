using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportApp.Persistense.Data
{
    public class SportDbContextFactoryDesignTime : IDesignTimeDbContextFactory<SportDbContext>
    {
        SportDbContext IDesignTimeDbContextFactory<SportDbContext>.CreateDbContext(string[] args)
        {

            var optionsBuilder = new DbContextOptionsBuilder<SportDbContext>();

            optionsBuilder.UseMySql(
             "server=localhost;database=sport_db;user=root;password=Kioma220;",
             new MySqlServerVersion(new Version(8, 0, 34))
         );

            return new SportDbContext(optionsBuilder.Options);
        }
    }
}
