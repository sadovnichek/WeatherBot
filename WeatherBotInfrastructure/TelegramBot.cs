using BotInfrastructure.Abstractions;
using BotInfrastructure.Extensions;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace BotInfrastructure
{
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

        public async Task ReceiveAsync(Update update)
        {
            try
            {
                if (update != null 
                    && update.Message != null 
                    && update.Message.Text != null
                    && update.Message.Chat != null)
                {
                    var messageTextTokens = update.Message.Text.Trim().Split();
                    var command = messageTextTokens[0];
                    var args = messageTextTokens.Skip(1).ToArray();
                    var chatId = update.Message.Chat.Id;
                    var messageTime = update.Message.Date.ToUnixEpoch();

                    await PerformCommand(command, args, chatId, messageTime);

                    _logger.LogDebug("Username:{username}\nName:{name}\nRequest:{request}\nTime UTC:{time}\n",
                        update.Message.Chat.Username,
                        update.Message.Chat.FirstName,
                        update.Message.Text,
                        DateTime.UtcNow);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception:{message}\nStackTrace:{stacktrace}\n",
                    ex.Message,
                    ex.StackTrace);

                if (update != null && update.Message != null)
                    await SendMessage(update.Message.Chat.Id, PlainReply.OnError().BuildMessage());
            }
        }

        public async Task PerformCommand(string command, string[] args, long chatId, long messageTime)
        {
            if (!_commandHandler.TryGetCommand(command, out var instance))
            {
                await SendMessage(chatId, "Неизвестная команда");
                return;
            }

            var userInfo = new UserInfo()
            {
                ChatId = chatId,
                LastMessageTimeUtc = messageTime
            };

            var reply = await instance.Execute(userInfo, args);

            while (reply != null)
            {
                var text = reply.BuildMessage();
                await SendMessage(chatId, text);
                reply = reply.Next;
            }
        }

        private async Task SendMessage(long chatId, string message)
        {
            await _bot.SendMessage(chatId,
                    message,
                    Telegram.Bot.Types.Enums.ParseMode.Markdown);
        }
    }
}