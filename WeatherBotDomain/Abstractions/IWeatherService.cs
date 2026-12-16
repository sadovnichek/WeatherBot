using WeatherBotDomain.Entities;
using WeatherBotDomain.Replies;

namespace WeatherBotDomain.Abstractions
{
    public interface IWeatherService
    {
        string GetDescription(int weatherCode);

        string GetDescription(WeatherType weather);

        string GetEmoji(int weatherCode, bool isNight = false);

        string GetEmoji(WeatherType weather, bool isNight = false);

        bool IsWordingNeeded(int weatherCode);

        bool IsPrecipitationExpected(int[] weatherCodes);

        bool IsPrecipitation(int weatherCode);

        bool IsPrecipitation(WeatherType weather);

        WeatherType GetWeather(int weatherCode);

        WeatherReply GetReply(string timePointer,
            DateTime timeNow,
            bool isGreetingNeeded,
            int[] weatherCodes,
            double[] temperatures);
    }
}