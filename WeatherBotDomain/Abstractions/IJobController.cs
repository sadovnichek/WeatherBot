using BotInfrastructure.Database;

namespace WeatherBotDomain.Abstractions
{
    public interface IJobController
    {
        Task AddJobAsync(long userId, string commandName, DateTime nextScheduledExecution);

        IEnumerable<Job> GetAllJobsByUserId(long userId);

        Task<bool> TryDeleteJobAsync(long userId, string commandName);
    }
}