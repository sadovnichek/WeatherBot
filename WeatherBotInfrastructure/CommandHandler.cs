using BotInfrastructure.Abstractions;

namespace BotInfrastructure
{
    public class CommandHandler : ICommandHandler
    {
        private Dictionary<string, ICommand> _commands = new();

        public CommandHandler(IEnumerable<ICommand> commands)
        {
            _commands = commands.ToDictionary(c => c.Name, c => c);
        }

        public void RegisterCommand(ICommand command)
        {
            _commands.TryAdd(command.Name, command);
        }

        public bool TryGetCommand(string name, out ICommand command)
        {
            if (!_commands.TryGetValue(name, out var result))
            {
                command = null;
                return false;
            }

            command = result;
            return true;
        }

        public IEnumerable<ICommand> GetAllCommands()
        {
            return _commands.Values;
        }
    }
}