using System;
using System.Collections;
using System.Collections.Generic;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class ElementAtOrValueNoneTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(10)]
        [InlineData(-100)]
        public void ElementAtOrValueNone_should_return_none_when_sequence_is_empty(int index)
        {
            var subject = Array.Empty<int>();

            var result = subject.ElementAtOrValueNone(index);
            AssertValueMaybe.IsNone(result);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(100)]
        [InlineData(-1)]
        [InlineData(-19)]
        public void ElementAtOrValueNone_should_return_none_when_index_is_not_in_range(int index)
        {
            var subject = new[] { "first", "second", "third" };

            var result = subject.ElementAtOrValueNone(index);

            AssertValueMaybe.IsNone(result);
        }

        [Theory]
        [InlineData(0, "first")]
        [InlineData(1, "second")]
        [InlineData(2, "third")]
        public void ElementAtOrValueNone_should_return_some_when_index_is_in_range(int index, string expectedResult)
        {
            var subject = new[] { "first", "second", "third" };

            var result = subject.ElementAtOrValueNone(index);

            AssertValueMaybe.IsSome(result);

            var reducedResult = (string)result;
            Assert.Equal(expectedResult, reducedResult);
        }

        [Fact]
        public void ElementAtOrValueNone_should_throw_when_element_at_index_is_null()
        {
            var subject = new[] { "first", null, "third" };

            Assert.Throws<ArgumentNullException>(
                () => subject.ElementAtOrValueNone(1));
        }

        [Fact]
        public void ElementAtOrValueNone_should_not_enumerate_past_index()
        {
            IEnumerable<string> Sequence()
            {
                yield return "first";
                yield return "second";
                throw new InvalidOperationException("Enumerated past the index.");
            }

            var result = Sequence().ElementAtOrValueNone(1);

            AssertValueMaybe.IsSome(result, "second");
        }

        [Fact]
        public void ElementAtOrValueNone_should_return_none_when_index_is_not_in_range_of_lazy_sequence()
        {
            IEnumerable<string> Sequence()
            {
                yield return "first";
                yield return "second";
            }

            var result = Sequence().ElementAtOrValueNone(2);

            AssertValueMaybe.IsNone(result);
        }

        [Fact]
        public void ElementAtOrValueNone_should_throw_when_sequence_is_null()
        {
            int[] subject = null;

            Assert.Throws<ArgumentNullException>(
                () => subject.ElementAtOrValueNone(0));
        }

        [Fact]
        public void ElementAtOrValueNone_should_return_some_without_enumerating_when_index_is_in_range_of_read_only_list()
        {
            var subject = new ReadOnlyListOnly<string>("first", "second", "third");

            var result = subject.ElementAtOrValueNone(1);

            AssertValueMaybe.IsSome(result, "second");
        }

        [Fact]
        public void ElementAtOrValueNone_should_return_none_when_index_is_not_in_range_of_read_only_list()
        {
            var subject = new ReadOnlyListOnly<string>("first", "second", "third");

            var result = subject.ElementAtOrValueNone(3);

            AssertValueMaybe.IsNone(result);
        }

        [Fact]
        public void ElementAtOrValueNone_should_throw_when_element_at_index_of_lazy_sequence_is_null()
        {
            IEnumerable<string> Sequence()
            {
                yield return "first";
                yield return null;
            }

            Assert.Throws<ArgumentNullException>(
                () => Sequence().ElementAtOrValueNone(1));
        }

        [Fact]
        public void ElementAtOrValueNone_should_throw_when_element_at_index_of_read_only_list_is_null()
        {
            var subject = new ReadOnlyListOnly<string>("first", null);

            Assert.Throws<ArgumentNullException>(
                () => subject.ElementAtOrValueNone(1));
        }

        // Implements IReadOnlyList<T> but not IList<T>, and refuses to be enumerated.
        class ReadOnlyListOnly<T> : IReadOnlyList<T>
        {
            readonly T[] _items;

            public ReadOnlyListOnly(params T[] items)
            {
                _items = items;
            }

            public T this[int index] => _items[index];

            public int Count => _items.Length;

            public IEnumerator<T> GetEnumerator() =>
                throw new InvalidOperationException("Expected indexing, not enumeration.");

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}