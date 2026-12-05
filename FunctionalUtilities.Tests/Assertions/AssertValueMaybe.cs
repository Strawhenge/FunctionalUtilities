using Xunit;

namespace FunctionalUtilities.Tests
{
    public static class AssertValueMaybe
    {
        public static void IsSome<T>(ValueMaybe<T> maybe)
        {
            maybe.Reduce(() => throw new IsNoneException());
        }

        public static void IsSome<T>(ValueMaybe<T> maybe, T expectedValue)
        {
            var value = maybe.Reduce(() => throw new IsNoneException());
            Assert.Equal(expectedValue, value);
        }

        public static void IsNone<T>(ValueMaybe<T> maybe)
        {
            maybe.Do(x => throw new IsSomeException(x!));
        }
    }
}