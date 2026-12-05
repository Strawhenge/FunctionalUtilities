using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class CombineTests
    {
        [Fact]
        public void Some_combined_with_some_should_return_some_with_original_value()
        {
            var value = new object();
            var some = ValueMaybe.Some(value);

            var result = some.Combine(() => ValueMaybe.Some(new object()));

            AssertValueMaybe.IsSome(result, expectedValue: value);
        }

        [Fact]
        public void Some_combined_with_none_should_return_some_with_original_value()
        {
            var value = new object();
            var some = ValueMaybe.Some(value);

            var result = some.Combine(ValueMaybe.None<object>);

            AssertValueMaybe.IsSome(result, expectedValue: value);
        }

        [Fact]
        public void None_combined_with_some_should_return_some_with_new_value()
        {
            var none = ValueMaybe.None<object>();

            var value = new object();
            var result = none.Combine(() => ValueMaybe.Some(value));

            AssertValueMaybe.IsSome(result, expectedValue: value);
        }

        [Fact]
        public void None_combined_with_none_should_return_none()
        {
            var none = ValueMaybe.None<object>();

            var result = none.Combine(ValueMaybe.None<object>);

            AssertValueMaybe.IsNone(result);
        }

        [Fact]
        public void Some_should_not_invoke_the_function()
        {
            var hasInvoked = false;

            var some = ValueMaybe.Some(new object());

            some.Combine(() =>
            {
                hasInvoked = true;
                return ValueMaybe.None<object>();
            });

            Assert.False(hasInvoked);
        }
    }
}