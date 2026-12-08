using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace BotInfrastructure.Database
{
    // Class for performing migrations on a local machine
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            var directoryPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var path = Path.Combine(directoryPath, "WeatherBotStorage", "wb.db");
            optionsBuilder.UseSqlite($"Data Source={path}");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}