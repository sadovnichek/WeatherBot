using BotInfrastructure;
using BotInfrastructure.Abstractions;
using WeatherBotDomain.Abstractions;

namespace WeatherBotDomain.Commands
{
    public class RemoveTimeCommand : ICommand
    {
        private readonly IJobController _jobController;
        private readonly IUserService _userService;

        public string Description => "";

        public string Name => "/removeTime";

        public RemoveTimeCommand(IJobController jobController,
            IUserService userService)
        {
            _jobController = jobController;
            _userService = userService;
        }

        public async Task<Reply?> Execute(UserInfo userInfo, string[] args)
        {
            _userService.CreateIfNotExists(userInfo.ChatId);
            var user = _userService.UpdateUserLastQueryTime(userInfo.ChatId, userInfo.LastMessageTimeUtc);

            if (args.Length != 1)
                return new PlainReply($"Пример использования команды:\n{Name} today");

            var commandName = "/" + args[0];

            var isSuccess = await _jobController.TryDeleteJobAsync(user.Id, commandName);

            if (!isSuccess)
                return new PlainReply("Попробуйте еще раз");

            return new PlainReply($"Время выполнения команды {commandName} успешно удалено");
        }
    }
}