using Microsoft.EntityFrameworkCore;

namespace BotInfrastructure.Database
{
    [PrimaryKey(nameof(UserId), nameof(CommandName))]
    public class Job
    {
        public long UserId { get; set; }

        public required string CommandName { get; set; }

        public required DateTime NextScheduledExecution { get; set; }
    }
}