using System;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class ConversionTests
    {
        [Fact]
        public void ToNullable_should_return_value_for_some()
        {
            int? result = ValueMaybe.Some(5).ToNullable();

            Assert.Equal(5, result);
        }

        [Fact]
        public void ToNullable_should_return_null_for_none()
        {
            int? result = ValueMaybe.None<int>().ToNullable();

            Assert.Null(result);
        }

        [Fact]
        public void ToValueMaybe_should_return_some_when_nullable_has_value()
        {
            int? nullable = 5;

            AssertValueMaybe.IsSome(nullable.ToValueMaybe(), 5);
        }

        [Fact]
        public void ToValueMaybe_should_return_none_when_nullable_is_null()
        {
            int? nullable = null;

            AssertValueMaybe.IsNone(nullable.ToValueMaybe());
        }

        [Fact]
        public void Flatten_should_return_inner_some()
        {
            var nested = ValueMaybe.Some(ValueMaybe.Some(5));

            AssertValueMaybe.IsSome(nested.Flatten(), 5);
        }

        [Fact]
        public void Flatten_should_return_none_when_inner_is_none()
        {
            var nested = ValueMaybe.Some(ValueMaybe.None<int>());

            AssertValueMaybe.IsNone(nested.Flatten());
        }

        [Fact]
        public void Flatten_should_return_none_when_outer_is_none()
        {
            var nested = ValueMaybe.None<ValueMaybe<int>>();

            AssertValueMaybe.IsNone(nested.Flatten());
        }

        [Fact]
        public void ToValueMaybe_should_return_some_when_maybe_is_some()
        {
            var value = new object();

            AssertValueMaybe.IsSome(Maybe.Some(value).ToValueMaybe(), value);
        }

        [Fact]
        public void ToValueMaybe_should_return_none_when_maybe_is_none()
        {
            AssertValueMaybe.IsNone(Maybe.None<object>().ToValueMaybe());
        }

        [Fact]
        public void ToValueMaybe_should_throw_when_maybe_is_null()
        {
            Maybe<object> maybe = null;

            Assert.Throws<ArgumentNullException>(
                () => maybe.ToValueMaybe());
        }

        [Fact]
        public void ToMaybe_should_return_some_when_value_maybe_is_some()
        {
            var value = new object();

            AssertMaybe.IsSome(ValueMaybe.Some(value).ToMaybe(), value);
        }

        [Fact]
        public void ToMaybe_should_return_none_when_value_maybe_is_none()
        {
            AssertMaybe.IsNone(ValueMaybe.None<object>().ToMaybe());
        }
    }
}