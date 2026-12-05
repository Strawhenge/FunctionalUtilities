using System;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class NoneTests
    {
        [Fact]
        public void Default_should_be_none()
        {
            AssertValueMaybe.IsNone(default(ValueMaybe<string>));
        }

        [Fact]
        public void Parameterless_constructor_should_create_none()
        {
            AssertValueMaybe.IsNone(new ValueMaybe<string>());
        }

        [Fact]
        public void Reduce_should_return_fallback_result()
        {
            const string expected = "This is the string.";

            var subject = ValueMaybe.None<string>();

            var actual = subject.Reduce(fallback: () => expected);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Reduce_should_return_fallback_value()
        {
            var subject = ValueMaybe.None<string>();

            var actual = subject.Reduce("Fallback");

            Assert.Equal("Fallback", actual);
        }

        [Fact]
        public void Reduce_should_return_null_when_fallback_value_is_null()
        {
            var subject = ValueMaybe.None<string>();

            var actual = subject.Reduce((string)null);

            Assert.Null(actual);
        }

        [Fact]
        public void Do_should_not_invoke_action()
        {
            var hasInvoked = false;

            var subject = ValueMaybe.None<object>();

            subject.Do(_ => hasInvoked = true);

            Assert.False(hasInvoked);
        }

        [Fact]
        public void Map_should_return_none_without_invoking_mapping()
        {
            var subject = ValueMaybe.None<string>();

            var result = subject.Map<int>(_ => throw new Exception("Unexpected mapping call."));

            AssertValueMaybe.IsNone(result);
        }

        [Fact]
        public void Where_should_return_none_without_invoking_predicate()
        {
            var hasInvoked = false;

            var subject = ValueMaybe.None<string>();

            var result = subject.Where(_ =>
            {
                hasInvoked = true;
                return true;
            });

            AssertValueMaybe.IsNone(result);
            Assert.False(hasInvoked);
        }

        [Fact]
        public void HasSome_should_return_false()
        {
            var subject = ValueMaybe.None<string>();

            Assert.False(subject.HasSome());
        }

        [Fact]
        public void HasSome_should_return_false_and_default_value()
        {
            var subject = ValueMaybe.None<string>();

            Assert.False(subject.HasSome(out var actual));
            Assert.Null(actual);
        }
    }
}