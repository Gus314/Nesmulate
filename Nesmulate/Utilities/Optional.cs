namespace Nesmulate.Utilities
{
    public class Optional<T>
    {
        public bool HasValue { get; }
        public T Value { get; }

        public Optional()
        {
            HasValue = false;
        }

        public Optional(T value)
        {
            Value = value;
            HasValue = true;
        }
    }
}
