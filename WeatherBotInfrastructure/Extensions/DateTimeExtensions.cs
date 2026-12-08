namespace BotInfrastructure.Extensions
{
    public static class DateTimeExtensions
    {
        public static long ToUnixEpoch(this DateTime dateTime)
        {
            var dateTimeOffset = new DateTimeOffset(dateTime);
            return dateTimeOffset.ToUnixTimeSeconds();
        }

        public static TimeOnly TimeOnly(this DateTime dateTime)
        {
            return new TimeOnly(dateTime.Hour, dateTime.Minute, dateTime.Second);
        }

        public static DateOnly DateOnly(this DateTime dateTime)
        {
            return new DateOnly(dateTime.Year, dateTime.Month, dateTime.Day);
        }
    }
}