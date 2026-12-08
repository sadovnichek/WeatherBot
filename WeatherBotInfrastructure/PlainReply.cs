using BotInfrastructure.Abstractions;

namespace BotInfrastructure
{
    public class PlainReply : Reply
    {
        private static readonly PlainReply _onError;
        private readonly string _text;

        static PlainReply()
        {
            _onError = new PlainReply("🛠️ Произошла ошибка. Мы уже занимаемся ее исправлением");
        }

        public PlainReply(string text)
        {
            ArgumentNullException.ThrowIfNull(text);
            _text = text;
        }

        public override string BuildMessage()
        {
            return _text;
        }

        public static Reply OnError() => _onError;
    }
}