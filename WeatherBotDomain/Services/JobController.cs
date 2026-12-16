using BotInfrastructure.Database;
using WeatherBotDomain.Abstractions;

namespace WeatherBotDomain.Services
{
    public class JobController : IJobController
    {
        private readonly AppDbContext _dbContext;

        public JobController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        //Create+Update?
        public async Task AddJobAsync(long userId, string commandName, DateTime nextScheduledExecution)
        {
            var existedJob = await _dbContext.Jobs.FindAsync(userId, commandName);
            if (existedJob != null)
            {
                existedJob.NextScheduledExecution = nextScheduledExecution;
            }
            else
            {
                await _dbContext.Jobs.AddAsync(new Job()
                {
                    UserId = userId,
                    CommandName = commandName,
                    NextScheduledExecution = nextScheduledExecution
                });
            }
            await _dbContext.SaveChangesAsync();
        }

        public IEnumerable<Job> GetAllJobsByUserId(long userId)
        {
            return _dbContext.Jobs.Where(j => j.UserId == userId);
        }

        public async Task<bool> TryDeleteJobAsync(long userId, string commandName)
        {
            var job = await _dbContext.Jobs.FindAsync(userId, commandName);

            if (job != null)
            {
                _dbContext.Jobs.Remove(job);
                _dbContext.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
