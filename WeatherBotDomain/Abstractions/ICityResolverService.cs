using BotInfrastructure.Database;
using WeatherBotDomain.Entities;

namespace WeatherBotDomain.Abstractions
{
    public interface ICityResolverService
    {
        Coordinates? TryResolve(string cityName);

        long? GetCityIdByName(string cityName);

        City? GetCityById(long cityId);
    }
}