namespace FunctionalUtilities
{
    public static class ValueMaybe
    {
        public static ValueMaybe<T> Some<T>(T value) => new ValueMaybe<T>(value);

        public static ValueMaybe<T> None<T>() => default;

        public static ValueMaybe<T> NotNull<T>(T value) => ReferenceEquals(value, null)
            ? None<T>()
            : Some(value);

        public static ValueMaybe<string> NotNullOrEmpty(string value) => string.IsNullOrEmpty(value)
            ? None<string>()
            : Some(value);

        public static ValueMaybe<string> NotNullOrWhiteSpace(string value) => string.IsNullOrWhiteSpace(value)
            ? None<string>()
            : Some(value);
    }
}