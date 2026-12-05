using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class WhereHasTests
    {
        [Fact]
        public void None_should_return_false()
        {
            var maybe = ValueMaybe.None<string>();

            Assert.False(
                maybe.WhereHas(s => s.Contains("abc")));
        }

        [Fact]
        public void None_should_not_invoke_predicate()
        {
            var hasInvoked = false;

            var maybe = ValueMaybe.None<string>();

            maybe.WhereHas(_ =>
            {
                hasInvoked = true;
                return true;
            });

            Assert.False(hasInvoked);
        }

        [Fact]
        public void Some_should_return_false_when_predicate_is_false()
        {
            var maybe = ValueMaybe.Some("123");

            Assert.False(
                maybe.WhereHas(s => s.Contains("abc")));
        }

        [Fact]
        public void Some_should_return_true_when_predicate_is_true()
        {
            var maybe = ValueMaybe.Some("abc123");

            Assert.True(
                maybe.WhereHas(s => s.Contains("abc")));
        }
    }
}