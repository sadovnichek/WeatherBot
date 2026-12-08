namespace BotInfrastructure.Abstractions
{
    public abstract class Reply : IReply
    {
        public Reply? Next { get; private set; }

        public bool HasNext => Next != null;

        private Reply _root;

        public Reply()
        {
            _root = this;
        }

        public abstract string BuildMessage();

        public Reply FollowWith(Reply reply)
        {
            if (_root == null)
                _root = this;

            Next = reply;
            reply._root = _root;
            return _root;
        }
    }
}