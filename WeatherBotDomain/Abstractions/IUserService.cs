using BotInfrastructure.Database;

namespace WeatherBotDomain.Abstractions
{
    public interface IUserService
    {
        User? GetUser(long userId);

        User GetUserByChatId(long chatId);

        User UpdateUserLastQueryTime(long chatId, long lastQueryTime);

        User UpdateUserDefaultCityId(long chatId, long defaultCityId);

        User CreateUser(long chatId);

        bool UserExists(long chatId);

        void CreateIfNotExists(long chatId);

        IEnumerable<User> GetAllUsers();
    }
}