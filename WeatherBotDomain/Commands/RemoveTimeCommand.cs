using BotInfrastructure;
using BotInfrastructure.Abstractions;
using WeatherBotDomain.Abstractions;

namespace WeatherBotDomain.Commands
{
    public class RemoveTimeCommand : ICommand
    {
        private readonly IJobController _jobController;
        private readonly IUserService _userService;

        private static PlainReply _onError = new PlainReply($"Пример вызова команды:\n/removeTime today");

        public string Description => "убрать время выполения команды";

        public string Name => "/removeTime";

        public RemoveTimeCommand(IJobController jobController,
            IUserService userService)
        {
            _jobController = jobController;
            _userService = userService;
        }

        public async Task<Reply?> ExecuteAsync(UserInfo userInfo, string[] args)
        {
            _userService.CreateIfNotExists(userInfo.ChatId);
            var user = _userService.UpdateUserLastQueryTime(userInfo.ChatId, userInfo.LastMessageTimeUtc);

            if (args.Length != 1)
                return _onError;

            var commandName = "/" + args[0];

            var isSuccess = await _jobController.TryDeleteJobAsync(user.Id, commandName);

            if (!isSuccess)
                return new PlainReply($"Команда {commandName} не найдена");

            return new PlainReply($"Время выполнения команды {commandName} успешно удалено");
        }
    }
}