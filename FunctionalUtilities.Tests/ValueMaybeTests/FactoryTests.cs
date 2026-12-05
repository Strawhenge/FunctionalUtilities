using System;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class FactoryTests
    {
        [Fact]
        public void Some_should_throw_when_value_is_null()
        {
            Assert.Throws<ArgumentNullException>(
                () => ValueMaybe.Some<string>(null));
        }

        [Fact]
        public void None_should_equal_default()
        {
            Assert.Equal(default(ValueMaybe<string>), ValueMaybe.None<string>());
        }

        [Fact]
        public void NotNull_should_return_some_when_value_is_not_null()
        {
            AssertValueMaybe.IsSome(ValueMaybe.NotNull("text"), "text");
        }

        [Fact]
        public void NotNull_should_return_none_when_value_is_null()
        {
            AssertValueMaybe.IsNone(ValueMaybe.NotNull<string>(null));
        }

        [Fact]
        public void NotNull_should_return_some_for_a_value_type()
        {
            AssertValueMaybe.IsSome(ValueMaybe.NotNull(0), 0);
        }

        [Fact]
        public void NotNull_should_return_none_when_nullable_value_type_is_null()
        {
            int? value = null;

            AssertValueMaybe.IsNone(ValueMaybe.NotNull(value));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void NotNullOrEmpty_should_return_none_when_null_or_empty(string value)
        {
            AssertValueMaybe.IsNone(ValueMaybe.NotNullOrEmpty(value));
        }

        [Theory]
        [InlineData("text")]
        [InlineData(" ")]
        public void NotNullOrEmpty_should_return_some_otherwise(string value)
        {
            AssertValueMaybe.IsSome(ValueMaybe.NotNullOrEmpty(value), value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData("\t")]
        public void NotNullOrWhiteSpace_should_return_none_when_null_empty_or_white_space(string value)
        {
            AssertValueMaybe.IsNone(ValueMaybe.NotNullOrWhiteSpace(value));
        }

        [Fact]
        public void NotNullOrWhiteSpace_should_return_some_otherwise()
        {
            AssertValueMaybe.IsSome(ValueMaybe.NotNullOrWhiteSpace(" text "), " text ");
        }
    }
}