using BotInfrastructure;
using BotInfrastructure.Abstractions;
using BotInfrastructure.Database;
using BotInfrastructure.Extensions;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using System.Text.RegularExpressions;
using WeatherBotDomain.Abstractions;

namespace WeatherBotDomain.Commands
{
    public class ExecutableAttribute : Attribute
    {

    }

    public interface IJobController
    {
        Task AddJobAsync(long userId, string commandName, DateTime nextScheduledExecution);

        IEnumerable<Job> GetAllJobsByUserId(long userId);

        Task<bool> TryDeleteJobAsync(long userId, string commandName);
    }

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
            _timer = new Timer(async (x) => await Run(x), null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            return Task.CompletedTask;
        }

        private async Task Run(object? state)
        {
            var jobes = ScanTable();

            foreach (var job in jobes)
            {
                var chatId = _userService.GetUser(job.UserId)!.ChatId; // TODO: check for null
                await _bot.PerformCommand(job.CommandName, [], chatId, DateTime.UtcNow.ToUnixEpoch());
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

    //TODO: /mySchedule command

    public class SetTimeCommand : ICommand
    {
        private readonly IJobController _jobController;
        private readonly IUserService _userService;
        private readonly ICityResolverService _cityResolverService;
        private readonly ICommandHandler _commandHandler;
        private HashSet<string> _executableCommands;

        private static PlainReply _usageExample = new PlainReply("Пример вызова команды:\n/setTime today 8:00");

        public string Description => "установить время выполнения команды на каждый день";

        public string Name => "/setTime";

        public SetTimeCommand(IJobController jobController,
            IUserService userService,
            ICityResolverService cityResolverService,
            ICommandHandler commandHandler)
        {
            _jobController = jobController;
            _userService = userService;
            _cityResolverService = cityResolverService;
            _commandHandler = commandHandler;

            _executableCommands = _commandHandler.GetAllCommands()
                .Where(c => c.GetType().GetCustomAttribute<ExecutableAttribute>() != null)
                .Select(x => x.Name)
                .ToHashSet();
        }

        public async Task<Reply?> Execute(UserInfo userInfo, string[] args)
        {
            _userService.CreateIfNotExists(userInfo.ChatId);
            var user = _userService.UpdateUserLastQueryTime(userInfo.ChatId, userInfo.LastMessageTimeUtc);

            if (args.Length != 2)
                return _usageExample;

            var commandName = "/" + args[0];
            var time = args[1].Split(":");

            if (!_commandHandler.TryGetCommand(commandName, out var commandHandler))
            {
                return new PlainReply($"Команды {commandName} не существует")
                    .FollowWith(new PlainReply("Используйте команду /help"));
            }
            if (!_executableCommands.Contains(commandHandler.Name))
            {
                return new PlainReply($"Команда {commandName} не может быть исполнена")
                    .FollowWith(new PlainReply($"Список исполнимых команд:\n{string.Join("\n", _executableCommands)}"));
            }

            if (time.Length != 2 || !int.TryParse(time[0], out var hour) || !int.TryParse(time[1], out var minute))
            {
                return _usageExample;
            }
            if (hour < 0 || hour > 23 || minute < 0 || minute > 59)
            {
                return _usageExample;
            }

            var userCityId = _userService.GetUserByChatId(userInfo.ChatId).DefaultCityId;

            if (userCityId == null)
            {
                // TODO
                throw new NotImplementedException();
            }

            var city = _cityResolverService.GetCityById(userCityId.Value);

            if (city == null)
            {
                // TODO
                throw new NotImplementedException();
            }

            var utcOffset = int.Parse(Regex.Match(city.Utc, "(?<=UTC)(\\+|\\-)\\d+").Value);

            var executionTimeUtc = new TimeOnly(hour - utcOffset, minute);

            var nextScheduledExecution = (executionTimeUtc < DateTime.UtcNow.TimeOnly())
                ? new DateTime(DateTime.UtcNow.AddDays(1).DateOnly(), executionTimeUtc) // if already in the past
                : new DateTime(DateTime.UtcNow.DateOnly(), executionTimeUtc); // if in the future

            await _jobController.AddJobAsync(user.Id, commandName, nextScheduledExecution);

            return new PlainReply($"Время выполнения команды {commandName} успешно установлено");
        }
    }
}