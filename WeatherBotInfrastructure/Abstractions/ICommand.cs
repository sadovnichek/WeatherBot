namespace BotInfrastructure.Abstractions
{
    public interface ICommand
    {
        string Description { get; }

        string Name { get; }

        Task<Reply?> ExecuteAsync(UserInfo userInfo, string[] args);
    }
}