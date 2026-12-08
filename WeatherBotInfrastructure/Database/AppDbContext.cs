using Microsoft.EntityFrameworkCore;

namespace BotInfrastructure.Database
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        public DbSet<City> Cities => Set<City>();

        public DbSet<Job> Jobs => Set<Job>();
    }
}