using BotInfrastructure.Abstractions;

namespace BotInfrastructure
{
    public class DummyBot : IBot
    {
        public async Task PerformCommandAsync(string command, string[] args, long chatId, long messageTime)
        {
            await Task.Run(() => Console.WriteLine($"Run command {command} with arguments {string.Join(" ", args)} with chatId {chatId} with time {messageTime}"));
        }

        public Task ReceiveAsync(UpdateInfo updateInfo)
        {
            throw new NotImplementedException();
        }
    }
}