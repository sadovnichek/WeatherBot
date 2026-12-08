using System.ComponentModel.DataAnnotations;

namespace BotInfrastructure.Database
{
    public class User
    {
        [Key]
        public long Id { get; set; }

        public long ChatId { get; set; }

        public long? DefaultCityId { get; set; }

        public long? LastQueryTime { get; set; }

        public override string ToString()
        {
            return $"\nId={Id}\nChatId={ChatId}\nDefaultCityId={DefaultCityId}\nLastQueryTime={LastQueryTime}\n";
        }
    }
}