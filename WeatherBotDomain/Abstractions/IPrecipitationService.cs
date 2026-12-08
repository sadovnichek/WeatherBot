using BotInfrastructure.Abstractions;

namespace WeatherBotDomain.Abstractions
{
    public interface IPrecipitationService
    {
        Reply GetPrecipitationForecast(int[] weatherCodes);
    }
}