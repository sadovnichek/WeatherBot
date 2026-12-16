using BotInfrastructure.Abstractions;
using BotInfrastructure.Database;
using BotInfrastructure.Extensions;
using Microsoft.Extensions.Hosting;
using WeatherBotDomain.Abstractions;

namespace WeatherBotDomain.Services
{
    public class JobRunner : IHostedService, IDisposable
    {
        private readonly IBot _bot;
        private readonly AppDbContext _dbContext;
        private readonly IUserService _userService;
        private Timer? _timer;

        public JobRunner(IBot bot,
            AppDbContext dbContext,
            IUserService userService)
        {
            _bot = bot;
            _dbContext = dbContext;
            _userService = userService;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(async (x) => await RunAsync(x), null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            return Task.CompletedTask;
        }

        private async Task RunAsync(object? state)
        {
            var jobes = ScanTable();

            foreach (var job in jobes)
            {
                var chatId = _userService.GetUser(job.UserId)!.ChatId; // TODO: check for null
                await _bot.PerformCommandAsync(job.CommandName, [], chatId, DateTime.UtcNow.ToUnixEpoch());
                job.NextScheduledExecution = job.NextScheduledExecution.AddDays(1);
                await Task.Delay(100);
                await _dbContext.SaveChangesAsync();
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        private IEnumerable<Job> ScanTable()
        {
            var utcNow = DateTime.UtcNow;
            var time = new TimeOnly(utcNow.Hour, utcNow.Minute);

            return _dbContext.Jobs.Where(j => utcNow >= j.NextScheduledExecution);
        }
    }
}