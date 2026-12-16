using BotInfrastructure;
using BotInfrastructure.Abstractions;
using WeatherBotDomain.Abstractions;

namespace WeatherBotDomain.Commands
{
    public class SetDefaultCityCommand : ICommand
    {
        private readonly ICityResolverService _cityResolverService;
        private readonly IUserService _userService;

        public string Description => "задать город по умолчанию";

        public string Name => "/setDefaultCity";

        public SetDefaultCityCommand(ICityResolverService cityResolverService,
            IUserService userService)
        {
            _cityResolverService = cityResolverService;
            _userService = userService;
        }

        public async Task<Reply?> ExecuteAsync(UserInfo userInfo, string[] args)
        {
            _userService.CreateIfNotExists(userInfo.ChatId);
            var user = _userService.UpdateUserLastQueryTime(userInfo.ChatId, userInfo.LastMessageTimeUtc);

            var cityName = args[0];
            var cityId = _cityResolverService.GetCityIdByName(cityName);
            if (cityId == null)
                return await Task.Run(() => new PlainReply("Не удалось определить город"));

            var chatId = userInfo.ChatId;
            try
            {
                _userService.UpdateUserDefaultCityId(chatId, cityId.Value);
                return await Task.Run(() => new PlainReply($"Город {cityName} установлен"));
            }
            catch (Exception)
            {
                return await Task.Run(() => new PlainReply("Команда завершилась с ошибкой"));
            }
        }
    }
}