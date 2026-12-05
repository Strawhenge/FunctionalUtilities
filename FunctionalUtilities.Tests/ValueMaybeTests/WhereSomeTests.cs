using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class WhereSomeTests
    {
        [Fact]
        public void WhereSome_should_return_empty_when_sequence_is_empty()
        {
            var maybeStrings = Array.Empty<ValueMaybe<string>>();

            var strings = maybeStrings
                .WhereSome()
                .ToArray();

            Assert.Empty(strings);
        }

        [Fact]
        public void WhereSome_should_return_empty_when_sequence_only_contains_none()
        {
            var maybeStrings = new[]
            {
                ValueMaybe.None<string>(),
                ValueMaybe.None<string>(),
                ValueMaybe.None<string>()
            };

            var strings = maybeStrings
                .WhereSome()
                .ToArray();

            Assert.Empty(strings);
        }

        [Fact]
        public void WhereSome_should_return_all_values_when_sequence_contains_some_and_none()
        {
            var maybeStrings = new[]
            {
                ValueMaybe.Some("hammer"),
                ValueMaybe.None<string>(),
                ValueMaybe.Some("screwdriver"),
                ValueMaybe.None<string>(),
                ValueMaybe.Some("saw")
            };

            var strings = maybeStrings
                .WhereSome()
                .ToArray();

            Assert.Equal(new[] { "hammer", "screwdriver", "saw" }, strings);
        }

        [Fact]
        public void WhereSome_should_throw_when_sequence_is_null()
        {
            ValueMaybe<string>[] maybeStrings = null;

            Assert.Throws<ArgumentNullException>(
                () => maybeStrings.WhereSome());
        }

        [Fact]
        public void WhereSome_should_not_enumerate_sequence_until_iterated()
        {
            var hasEnumerated = false;

            IEnumerable<ValueMaybe<string>> Sequence()
            {
                hasEnumerated = true;
                yield return ValueMaybe.Some("hammer");
            }

            var result = Sequence().WhereSome();

            Assert.False(hasEnumerated);

            Assert.Single(result);

            Assert.True(hasEnumerated);
        }
    }
}