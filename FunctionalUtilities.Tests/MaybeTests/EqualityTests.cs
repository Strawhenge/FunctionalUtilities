using Xunit;

namespace FunctionalUtilities.Tests.MaybeTests
{
    public class EqualityTests
    {
        [Fact]
        public void Equals_should_return_true_when_both_are_some_with_equal_values()
        {
            var first = Maybe.Some(new string('a', 3));
            var second = Maybe.Some(new string('a', 3));

            Assert.True(first.Equals(second));
            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equals_should_return_false_when_both_are_some_with_different_values()
        {
            var first = Maybe.Some("a");
            var second = Maybe.Some("b");

            Assert.False(first.Equals(second));
            Assert.False(first == second);
            Assert.True(first != second);
        }

        [Fact]
        public void Equals_should_return_true_when_both_are_none()
        {
            var first = Maybe.None<string>();
            var second = Maybe.None<string>();

            Assert.True(first.Equals(second));
            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equals_should_return_false_when_one_is_some_and_other_is_none()
        {
            var some = Maybe.Some("a");
            var none = Maybe.None<string>();

            Assert.False(some.Equals(none));
            Assert.False(none.Equals(some));
            Assert.False(some == none);
            Assert.True(some != none);
        }

        [Fact]
        public void Equals_should_return_false_when_some_holds_the_default_value_and_other_is_none()
        {
            var some = Maybe.Some(0);
            var none = Maybe.None<int>();

            Assert.False(some.Equals(none));
        }

        [Fact]
        public void Equals_should_return_true_when_object_is_equal_maybe()
        {
            object other = Maybe.Some(5);

            Assert.True(Maybe.Some(5).Equals(other));
        }

        [Fact]
        public void Equals_should_return_false_when_object_is_not_a_maybe_of_same_type()
        {
            var maybe = Maybe.Some(5);
            object value = 5;
            object maybeOfLong = Maybe.Some(5L);

            Assert.False(maybe.Equals(value));
            Assert.False(maybe.Equals(maybeOfLong));
            Assert.False(maybe.Equals((object)null));
            Assert.False(maybe.Equals(null));
        }

        [Fact]
        public void GetHashCode_should_return_same_value_when_maybes_are_equal()
        {
            Assert.Equal(
                Maybe.Some(new string('a', 3)).GetHashCode(),
                Maybe.Some(new string('a', 3)).GetHashCode());

            Assert.Equal(
                Maybe.None<string>().GetHashCode(),
                Maybe.None<string>().GetHashCode());
        }

        [Fact]
        public void Equality_operator_should_return_true_when_both_are_null()
        {
            Maybe<string> first = null;
            Maybe<string> second = null;

            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equality_operator_should_return_false_when_one_is_null()
        {
            Maybe<string> nullMaybe = null;
            var some = Maybe.Some("a");
            var none = Maybe.None<string>();

            Assert.False(some == nullMaybe);
            Assert.False(nullMaybe == some);
            Assert.False(none == nullMaybe);
            Assert.True(some != nullMaybe);
            Assert.True(nullMaybe != none);
        }
    }
}