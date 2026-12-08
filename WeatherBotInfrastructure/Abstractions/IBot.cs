namespace BotInfrastructure.Abstractions
{
    public interface IBot
    {
        Task PerformCommand(string command, string[] args, long chatId, long messageTime);
    }
}