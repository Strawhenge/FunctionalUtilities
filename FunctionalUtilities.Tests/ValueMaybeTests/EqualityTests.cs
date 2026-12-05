using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class EqualityTests
    {
        [Fact]
        public void Equals_should_return_true_when_both_are_some_with_equal_values()
        {
            var first = ValueMaybe.Some(new string('a', 3));
            var second = ValueMaybe.Some(new string('a', 3));

            Assert.True(first.Equals(second));
            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equals_should_return_false_when_both_are_some_with_different_values()
        {
            var first = ValueMaybe.Some("a");
            var second = ValueMaybe.Some("b");

            Assert.False(first.Equals(second));
            Assert.False(first == second);
            Assert.True(first != second);
        }

        [Fact]
        public void Equals_should_return_true_when_both_are_none()
        {
            var first = ValueMaybe.None<string>();
            var second = ValueMaybe.None<string>();

            Assert.True(first.Equals(second));
            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equals_should_return_false_when_one_is_some_and_other_is_none()
        {
            var some = ValueMaybe.Some("a");
            var none = ValueMaybe.None<string>();

            Assert.False(some.Equals(none));
            Assert.False(none.Equals(some));
            Assert.False(some == none);
            Assert.True(some != none);
        }

        [Fact]
        public void Equals_should_return_false_when_some_holds_the_default_value_and_other_is_none()
        {
            var some = ValueMaybe.Some(0);
            var none = ValueMaybe.None<int>();

            Assert.False(some.Equals(none));
        }

        [Fact]
        public void Equals_should_return_true_when_object_is_boxed_equal_maybe()
        {
            object boxed = ValueMaybe.Some(5);

            Assert.True(ValueMaybe.Some(5).Equals(boxed));
        }

        [Fact]
        public void Equals_should_return_false_when_object_is_not_a_maybe_of_same_type()
        {
            var maybe = ValueMaybe.Some(5);
            object value = 5;
            object maybeOfLong = ValueMaybe.Some(5L);

            Assert.False(maybe.Equals(value));
            Assert.False(maybe.Equals(maybeOfLong));
            Assert.False(maybe.Equals(null));
        }

        [Fact]
        public void GetHashCode_should_return_same_value_when_maybes_are_equal()
        {
            Assert.Equal(
                ValueMaybe.Some(new string('a', 3)).GetHashCode(),
                ValueMaybe.Some(new string('a', 3)).GetHashCode());

            Assert.Equal(
                ValueMaybe.None<string>().GetHashCode(),
                ValueMaybe.None<string>().GetHashCode());
        }
    }
}