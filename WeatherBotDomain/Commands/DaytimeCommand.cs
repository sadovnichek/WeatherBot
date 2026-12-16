using BotInfrastructure;
using BotInfrastructure.Abstractions;
using WeatherBotDomain.Abstractions;
using WeatherBotDomain.Entities;
using WeatherBotDomain.OpenMeteo;
using WeatherBotDomain.Replies;
using WeatherBotDomain.Utils;

namespace WeatherBotDomain.Commands
{
    [Executable]
    public class DaytimeCommand : ICommand
    {
        private readonly IWeatherApiController _controller;
        private readonly IWeatherApiClient _client;
        private readonly ICoordinateResolver _coordinateResolver;
        private readonly IUserService _userService;

        public string Description => "время заката и рассвета сегодня";

        public string Name => "/daytime";

        public DaytimeCommand(IWeatherApiController controller, 
            IWeatherApiClient client,
            ICoordinateResolver coordinateResolver,
            IUserService userService)
        {
            _controller = controller;
            _client = client;
            _coordinateResolver = coordinateResolver;
            _userService = userService;
        }

        public async Task<Reply?> ExecuteAsync(UserInfo userInfo, string[] args)
        {
            _userService.CreateIfNotExists(userInfo.ChatId);
            var user = _userService.UpdateUserLastQueryTime(userInfo.ChatId, userInfo.LastMessageTimeUtc);

            if (!_coordinateResolver.TryResolveCoordinates(user, args, out var message, out var coordinates))
            {
                return new PlainReply(message);
            }

            var request = new OpenMeteoWeatherRequest() 
            { 
                Coordinates = coordinates,
                ForecastDays = 1
            };

            var json = await _client.TrySendRequestAsync(request);
            var dto = _controller.TryProcessApiResponse(json);

            if (dto is null)
            {
                throw new ArgumentNullException("Failed to process api response");
            }

            var segment = new TimeSegment(dto.Sunrise, dto.Sunset);

            return new DaytimeReply(segment);
        }
    }
}