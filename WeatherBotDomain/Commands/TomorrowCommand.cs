using BotInfrastructure.Abstractions;
using WeatherBotDomain.Abstractions;
using WeatherBotDomain.Entities;
using WeatherBotDomain.Services;
using WeatherBotDomain.Utils;

namespace WeatherBotDomain.Commands
{
    [Executable]
    public class TomorrowCommand : WeatherCommand
    {
        public TomorrowCommand(IWeatherApiController controller,
            IWeatherApiClient client,
            IWeatherService weatherService,
            IPrecipitationService precipitationService,
            ICoordinateResolver coordinateResolver,
            IUserService userService)
            : base(controller, client, weatherService, precipitationService, coordinateResolver, userService)
        {

        }

        public override string Description => "погода, температура и осадки на завтра";

        public override string Name => "/tomorrow";

        protected override Reply GetPrecipitationForecast(WeatherInfo dto)
        {
            var weatherCodes = dto.WeatherCodes.Skip(24).Take(24).ToArray();
            return _precipitationService.GetPrecipitationForecast(weatherCodes);
        }

        protected override Reply ProcessResponse(WeatherInfo dto, bool isGreetingNeeded)
        {
            var temperatures = dto.Temperatures.Skip(24).ToArray();
            var sunriseHour = dto.Sunrise.Hour;
            var sunsetHour = dto.Sunset.Hour;
            var weatherCodes = dto.WeatherCodes.Skip(24 + sunriseHour + 1)
                .Take(sunsetHour - sunriseHour)
                .ToArray();

            return _weatherService.GetReply("Завтра", dto.Now, isGreetingNeeded, weatherCodes, temperatures);
        }
    }
}