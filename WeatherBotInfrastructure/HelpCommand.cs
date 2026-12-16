using BotInfrastructure.Abstractions;

namespace BotInfrastructure
{
    public class HelpCommand : ICommand
    {
        private readonly ICommandHandler _commandHandler;

        public string Description => "вывести список команд";

        public string Name => "/help";

        public HelpCommand(ICommandHandler commandHandler)
        {
            _commandHandler = commandHandler;
        }

        public async Task<Reply?> ExecuteAsync(UserInfo userInfo, string[] args)
        {
            return await Task.Run(() => new PlainReply(GetHelp()));
        }

        private string GetHelp()
        {
            return string.Join("\n",
                _commandHandler.GetAllCommands().Select(c => $"{c.Name} {c.Description}"));
        }
    }
}