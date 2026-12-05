using System;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class SomeTests
    {
        [Fact]
        public void Reduce_should_return_value()
        {
            const string expected = "This is the string.";

            var subject = ValueMaybe.Some(expected);

            var actual = subject.Reduce(
                fallback: () => throw new Exception("Unexpected call to reducer"));

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Reduce_should_return_value_instead_of_fallback_value()
        {
            var subject = ValueMaybe.Some("This is the string.");

            var actual = subject.Reduce("Fallback");

            Assert.Equal("This is the string.", actual);
        }

        [Fact]
        public void Do_should_pass_value_to_action()
        {
            var expected = new object();
            object actual = null;

            var subject = ValueMaybe.Some(expected);

            subject.Do(x => actual = x);

            Assert.Same(expected, actual);
        }

        [Fact]
        public void Do_should_return_equal_maybe()
        {
            var subject = ValueMaybe.Some(new object());

            var result = subject.Do(_ => { });

            Assert.Equal(subject, result);
        }

        [Fact]
        public void Map_should_pass_value_to_mapping()
        {
            var subject = ValueMaybe.Some("This is a string.");

            var result = subject.Map(x => x.Length);

            AssertValueMaybe.IsSome(result, 17);
        }

        [Fact]
        public void Where_should_return_equal_maybe_when_predicate_is_true()
        {
            var subject = ValueMaybe.Some("This is a string.");

            var result = subject.Where(x => x.Length > 0);

            Assert.Equal(subject, result);
        }

        [Fact]
        public void Where_should_return_none_when_predicate_is_false()
        {
            var subject = ValueMaybe.Some("This is a string.");

            var result = subject.Where(x => x.Length == 0);

            AssertValueMaybe.IsNone(result);
        }

        [Fact]
        public void HasSome_should_return_true()
        {
            var subject = ValueMaybe.Some("This is a string.");

            Assert.True(subject.HasSome());
        }

        [Fact]
        public void HasSome_should_return_true_and_value()
        {
            const string expected = "This is a string.";

            var subject = ValueMaybe.Some(expected);

            Assert.True(subject.HasSome(out var actual));
            Assert.Equal(expected, actual);
        }
    }
}