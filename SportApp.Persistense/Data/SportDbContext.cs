using Microsoft.EntityFrameworkCore;

namespace SportApp.Persistense.Data
{
    public class SportDbContext : DbContext
    {
        public SportDbContext(DbContextOptions<SportDbContext> options)
            :base(options)
        {
            //Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>()
                .OwnsOne<MemberInfo>(t => t.Info);
        }
    }
}
