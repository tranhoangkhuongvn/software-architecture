namespace nShop.Core
{
    public class DefaultStreamNameMapper(string prefix) : IStreamNameMapper
    {
        private readonly string _prefix = $"{prefix}:";

        public string Map(Guid id)
        {
            return $"{_prefix}{id:D}";
        }

        public static IStreamNameMapper Instance { get; } = new DefaultStreamNameMapper(string.Empty);
    }
}
