using BotInfrastructure.Abstractions;
using BotInfrastructure.Extensions;
using Microsoft.Extensions.Logging;
using Telegram.Bot;

namespace BotInfrastructure
{
    public class UpdateInfo
    {
        public required string Text { get; init; }

        public required long ChatId { get; init; }

        public required DateTime Date { get; init; }
    }

    public class TelegramBot : IBot
    {
        private readonly TelegramBotClient _bot;
        private readonly ICommandHandler _commandHandler;
        private readonly ILogger<TelegramBot> _logger;

        public TelegramBot(ICommandHandler commandHandler,
            BotToken botToken,
            ILogger<TelegramBot> logger)
        {
            _bot = new TelegramBotClient(botToken.Token);
            _commandHandler = commandHandler;
            _logger = logger;
        }

        public async Task ReceiveAsync(UpdateInfo updateInfo)
        {
            try
            {
                var messageTextTokens = updateInfo.Text.Split();
                var command = messageTextTokens[0];
                var args = messageTextTokens.Skip(1).ToArray();
                var chatId = updateInfo.ChatId;
                var messageTime = updateInfo.Date.ToUnixEpoch();

                await PerformCommandAsync(command, args, chatId, messageTime);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception:{message}\nStackTrace:{stacktrace}\n",
                    ex.Message,
                    ex.StackTrace);

                _logger.LogError("On message: {message}", updateInfo.Text);
                await SendMessageAsync(updateInfo.ChatId, PlainReply.OnError().BuildMessage());
            }
        }

        public async Task PerformCommandAsync(string command, string[] args, long chatId, long messageTime)
        {
            if (!_commandHandler.TryGetCommand(command, out var instance))
            {
                await SendMessageAsync(chatId, "Неизвестная команда");
                return;
            }

            var userInfo = new UserInfo()
            {
                ChatId = chatId,
                LastMessageTimeUtc = messageTime
            };

            var reply = await instance.ExecuteAsync(userInfo, args);

            while (reply != null)
            {
                var text = reply.BuildMessage();
                await SendMessageAsync(chatId, text);
                reply = reply.Next;
            }
        }

        private async Task SendMessageAsync(long chatId, string message)
        {
            await _bot.SendMessage(chatId,
                    message,
                    Telegram.Bot.Types.Enums.ParseMode.Markdown);
        }
    }
}