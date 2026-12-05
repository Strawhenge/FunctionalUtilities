using System;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class OperatorTests
    {
        [Fact]
        public void Implicit_conversion_should_return_some_with_value()
        {
            var exception = new Exception();

            ValueMaybe<Exception> maybe = exception;

            AssertValueMaybe.IsSome(maybe, exception);
        }

        [Fact]
        public void Explicit_conversion_should_return_value_for_some()
        {
            const string text = "This is the string.";

            var maybe = ValueMaybe.Some(text);

            var castedText = (string)maybe;

            Assert.Equal(text, castedText);
        }

        [Fact]
        public void Explicit_conversion_should_throw_for_none()
        {
            var maybe = ValueMaybe.None<string>();

            Assert.Throws<InvalidCastException>(() =>
            {
                _ = (string)maybe;
            });
        }
    }
}