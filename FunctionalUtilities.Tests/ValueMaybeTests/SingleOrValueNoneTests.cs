using System;
using System.Collections.Generic;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class SingleOrValueNoneTests
    {
        [Fact]
        public void SingleOrValueNone_should_return_none_when_sequence_is_empty()
        {
            var subject = Array.Empty<int>();

            var result = subject.SingleOrValueNone();
            var result2 = subject.SingleOrValueNone(_ => true);
            var result3 = subject.SingleOrValueNone(_ => false);

            AssertValueMaybe.IsNone(result);
            AssertValueMaybe.IsNone(result2);
            AssertValueMaybe.IsNone(result3);
        }

        [Fact]
        public void SingleOrValueNone_should_return_some_when_sequence_has_one_element()
        {
            var subject = new[] { 10 };

            var result = subject.SingleOrValueNone();

            AssertValueMaybe.IsSome(result);
            Assert.Equal(10, (int)result);
        }

        [Fact]
        public void SingleOrValueNone_should_throw_when_sequence_has_more_than_one_element()
        {
            var subject = new[] { 1, 0 };

            Assert.Throws<InvalidOperationException>(
                () => subject.SingleOrValueNone());
        }

        [Fact]
        public void SingleOrValueNone_should_return_none_when_predicate_does_not_match()
        {
            var subject = new[] { 1, 0 };

            var result = subject.SingleOrValueNone(_ => false);

            AssertValueMaybe.IsNone(result);
        }

        [Fact]
        public void SingleOrValueNone_should_return_some_when_predicate_matches_one_element()
        {
            var subject = new[] { 1, 6, 3 };

            var result = subject.SingleOrValueNone(x => x == 6);

            AssertValueMaybe.IsSome(result);
            Assert.Equal(6, (int)result);
        }

        [Fact]
        public void SingleOrValueNone_should_throw_when_predicate_matches_more_than_one_element()
        {
            var subject = new[] { 1, 1, 0 };

            Assert.Throws<InvalidOperationException>(
                () => subject.SingleOrValueNone(x => x == 1));
        }

        [Fact]
        public void SingleOrValueNone_should_throw_when_single_element_is_null()
        {
            var subject = new string[] { null };

            Assert.Throws<ArgumentNullException>(
                () => subject.SingleOrValueNone());
        }

        [Fact]
        public void SingleOrValueNone_should_throw_when_single_matching_element_is_null()
        {
            var subject = new[] { "first", null };

            Assert.Throws<ArgumentNullException>(
                () => subject.SingleOrValueNone(x => x != "first"));
        }

        [Fact]
        public void SingleOrValueNone_should_evaluate_predicate_once_per_element()
        {
            var subject = new[] { 1, 2, 3 };
            var calls = 0;

            var result = subject.SingleOrValueNone(x =>
            {
                calls++;
                return x == 2;
            });

            AssertValueMaybe.IsSome(result, 2);
            Assert.Equal(3, calls);
        }

        [Fact]
        public void SingleOrValueNone_should_throw_when_predicate_is_null()
        {
            var subject = new[] { 1 };

            Assert.Throws<ArgumentNullException>(
                () => subject.SingleOrValueNone(null));
        }

        [Fact]
        public void SingleOrValueNone_should_throw_when_sequence_is_null()
        {
            int[] subject = null;

            Assert.Throws<ArgumentNullException>(
                () => subject.SingleOrValueNone());

            Assert.Throws<ArgumentNullException>(
                () => subject.SingleOrValueNone(_ => true));
        }

        [Fact]
        public void SingleOrValueNone_should_return_some_when_null_element_does_not_match_predicate()
        {
            var subject = new[] { "first", null };

            var result = subject.SingleOrValueNone(x => x == "first");

            AssertValueMaybe.IsSome(result, "first");
        }

        [Fact]
        public void SingleOrValueNone_should_not_enumerate_past_second_match()
        {
            IEnumerable<int> Sequence()
            {
                yield return 1;
                yield return 1;
                throw new NotSupportedException("Enumerated past the second match.");
            }

            Assert.Throws<InvalidOperationException>(
                () => Sequence().SingleOrValueNone());
        }
    }
}