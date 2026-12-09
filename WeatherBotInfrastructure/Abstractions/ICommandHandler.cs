namespace BotInfrastructure.Abstractions
{
    public interface ICommandHandler
    {
        bool TryGetCommand(string name, out ICommand command);

        void RegisterCommand(ICommand command);

        IEnumerable<ICommand> GetAllCommands();
    }
}