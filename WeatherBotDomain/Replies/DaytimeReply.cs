using BotInfrastructure.Abstractions;
using WeatherBotDomain.Entities;

namespace WeatherBotDomain.Replies
{
    public class DaytimeReply(TimeSegment TimeSegment) : Reply
    {
        private static readonly string sunriseEmoji = "☀️";
        private static readonly string sunsetEmoji = "🌙";

        public override string BuildMessage()
        {
            return $"Рассвет: {sunriseEmoji} {TimeSegment.Start}\nЗакат: {sunsetEmoji} {TimeSegment.End}";
        }
    }
}