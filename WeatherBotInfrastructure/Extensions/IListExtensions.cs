namespace BotInfrastructure.Extensions
{
    public static class IListExtensions
    {
        /// <exception cref="ArgumentException"></exception>
        public static List<KeyValuePair<T, (int, int)>> ClassifyItemsByIndex<T>(this IList<T> items)
            where T : notnull
        {
            if (items.Count == 0)
                throw new ArgumentException("Sequence is empty");

            var result = new List<KeyValuePair<T, (int, int)>>();
            int begin = 0, end = items.Count - 1;
            for (var i = 1; i < items.Count + 1; i++)
            {
                if (i < items.Count && items[i].Equals(items[i - 1]))
                    continue;
                end = i - 1;
                result.Add(new(items[i - 1], (begin, end)));
                begin = i;
            }

            return result;
        }
    }
}