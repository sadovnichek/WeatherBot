namespace BotInfrastructure.Abstractions
{
    public interface IBot
    {
        Task ReceiveAsync(UpdateInfo updateInfo);

        Task PerformCommandAsync(string command, string[] args, long chatId, long messageTime);
    }
}