using System;
using System.Collections.Generic;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class ValueMaybeGetValueTests
    {
        [Fact]
        public void Missing_key_should_return_none()
        {
            var dictionary = new Dictionary<string, string>();

            AssertValueMaybe.IsNone(dictionary.ValueMaybeGetValue("key"));
        }

        [Fact]
        public void Existing_key_should_return_some_with_value()
        {
            var dictionary = new Dictionary<string, string> { ["key"] = "value" };

            AssertValueMaybe.IsSome(dictionary.ValueMaybeGetValue("key"), "value");
        }

        [Fact]
        public void Existing_key_with_null_value_should_throw()
        {
            var dictionary = new Dictionary<string, string> { ["key"] = null };

            Assert.Throws<ArgumentNullException>(
                () => dictionary.ValueMaybeGetValue("key"));
        }

        [Fact]
        public void Null_dictionary_should_throw()
        {
            Dictionary<string, string> dictionary = null;

            Assert.Throws<ArgumentNullException>(
                () => dictionary.ValueMaybeGetValue("key"));
        }
    }
}