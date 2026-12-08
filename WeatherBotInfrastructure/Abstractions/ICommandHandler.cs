namespace BotInfrastructure.Abstractions
{
    public interface ICommandHandler
    {
        bool TryGetCommand(string name, out ICommand command);

        IEnumerable<ICommand> GetAllCommands();
    }
}