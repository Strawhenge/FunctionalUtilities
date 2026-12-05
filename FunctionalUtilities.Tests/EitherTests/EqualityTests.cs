using Xunit;

namespace FunctionalUtilities.Tests.EitherTests
{
    public class EqualityTests
    {
        [Fact]
        public void Equals_should_return_true_when_both_are_left_with_equal_values()
        {
            var first = Either.Left<string, int>(new string('a', 3));
            var second = Either.Left<string, int>(new string('a', 3));

            Assert.True(first.Equals(second));
            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equals_should_return_true_when_both_are_right_with_equal_values()
        {
            var first = Either.Right<string, int>(5);
            var second = Either.Right<string, int>(5);

            Assert.True(first.Equals(second));
            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equals_should_return_false_when_values_are_different()
        {
            Assert.False(Either.Left<string, int>("a").Equals(Either.Left<string, int>("b")));
            Assert.False(Either.Right<string, int>(1).Equals(Either.Right<string, int>(2)));
            Assert.True(Either.Right<string, int>(1) != Either.Right<string, int>(2));
        }

        [Fact]
        public void Equals_should_return_false_when_sides_are_different_with_equal_values()
        {
            var left = Either.Left<int, int>(5);
            var right = Either.Right<int, int>(5);

            Assert.False(left.Equals(right));
            Assert.False(right.Equals(left));
            Assert.False(left == right);
            Assert.True(left != right);
        }

        [Fact]
        public void Equals_should_return_true_when_object_is_equal_either()
        {
            object other = Either.Right<string, int>(5);

            Assert.True(Either.Right<string, int>(5).Equals(other));
        }

        [Fact]
        public void Equals_should_return_false_when_object_is_not_an_either_of_same_type()
        {
            var either = Either.Right<string, int>(5);
            object value = 5;
            object eitherOfLong = Either.Right<string, long>(5L);

            Assert.False(either.Equals(value));
            Assert.False(either.Equals(eitherOfLong));
            Assert.False(either.Equals((object)null));
            Assert.False(either.Equals(null));
        }

        [Fact]
        public void GetHashCode_should_return_same_value_when_eithers_are_equal()
        {
            Assert.Equal(
                Either.Left<string, int>(new string('a', 3)).GetHashCode(),
                Either.Left<string, int>(new string('a', 3)).GetHashCode());

            Assert.Equal(
                Either.Right<string, int>(5).GetHashCode(),
                Either.Right<string, int>(5).GetHashCode());
        }

        [Fact]
        public void Equality_operator_should_return_true_when_both_are_null()
        {
            Either<string, int> first = null;
            Either<string, int> second = null;

            Assert.True(first == second);
            Assert.False(first != second);
        }

        [Fact]
        public void Equality_operator_should_return_false_when_one_is_null()
        {
            Either<string, int> nullEither = null;
            var right = Either.Right<string, int>(5);

            Assert.False(right == nullEither);
            Assert.False(nullEither == right);
            Assert.True(right != nullEither);
        }
    }
}