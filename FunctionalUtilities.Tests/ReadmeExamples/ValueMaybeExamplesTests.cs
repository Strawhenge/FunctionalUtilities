using Xunit;

namespace FunctionalUtilities.Tests.ReadmeExamples
{
    // These mirror the examples in the ValueMaybe section of README.md so that they
    // are compiled and run. When one changes, change the other.
    public class ValueMaybeExamplesTests
    {
        [Fact]
        public void Using_a_value_maybe()
        {
            ValueMaybe<string> some = ValueMaybe.Some("Ada");
            ValueMaybe<string> none = default;
            ValueMaybe<string> converted = "Ada";

            string greeting = some
                .Map(name => $"Hello, {name}")
                .Reduce("Hello, guest");

            bool equal = some == ValueMaybe.Some("Ada");

            int? nullable = 5;
            ValueMaybe<int> fromNullable = nullable.ToValueMaybe();

            Maybe<string> asMaybe = some.ToMaybe();
            ValueMaybe<string> backAgain = asMaybe.ToValueMaybe();

            ValueMaybe<int> firstBig = new[] { 3, 8, 12 }.FirstOrValueNone(n => n > 5);

            AssertValueMaybe.IsSome(some, "Ada");
            AssertValueMaybe.IsNone(none);
            AssertValueMaybe.IsSome(converted, "Ada");
            Assert.Equal("Hello, Ada", greeting);
            Assert.True(equal);
            AssertValueMaybe.IsSome(fromNullable, 5);
            AssertMaybe.IsSome(asMaybe, "Ada");
            AssertValueMaybe.IsSome(backAgain, "Ada");
            AssertValueMaybe.IsSome(firstBig, 8);
        }
    }
}