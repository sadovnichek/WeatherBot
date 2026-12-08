using System.ComponentModel.DataAnnotations;

namespace BotInfrastructure.Database
{
    public class City
    {
        [Key]
        public long Id { get; set; }

        public string Name { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string Utc { get; set; }
    }
}