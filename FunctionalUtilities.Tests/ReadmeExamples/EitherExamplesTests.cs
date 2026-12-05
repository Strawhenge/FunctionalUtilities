using System.Collections.Generic;
using Xunit;

namespace FunctionalUtilities.Tests.ReadmeExamples
{
    // These mirror the examples in the Either section of README.md so that they
    // are compiled and run. When one changes, change the other.
    public class EitherExamplesTests
    {
        static Either<string, int> Parse(string text)
        {
            if (int.TryParse(text, out var number))
                return number;

            return $"'{text}' is not a number";
        }

        [Fact]
        public void Creating_an_either()
        {
            Either<string, int> left = Either.Left<string, int>("failed");
            Either<string, int> right = Either.Right<string, int>(1);

            AssertEither.Left(left);
            AssertEither.Right(right);
            AssertEither.Right(Parse("21"));
            AssertEither.Left(Parse("abc"));
        }

        [Fact]
        public void Using_an_either()
        {
            string success = Parse("21")
                .MapRight(number => number * 2)
                .MapRight(number => $"Result: {number}")
                .ReduceRight(error => $"Error: {error}");

            string failure = Parse("abc")
                .MapRight(number => $"Result: {number}")
                .MapLeft(error => $"Error: {error}")
                .Reduce();

            Assert.Equal("Result: 42", success);
            Assert.Equal("Error: 'abc' is not a number", failure);
        }

        [Fact]
        public void Comparing_eithers()
        {
            bool equal = Parse("21") == Either.Right<string, int>(21);

            Assert.True(equal);
        }

        [Fact]
        public void Running_an_action_on_an_either()
        {
            var log = new List<string>();
            var total = 0;

            foreach (var input in new[] { "21", "abc", "4" })
            {
                Parse(input)
                    .DoLeft(error => log.Add(error))
                    .DoRight(number => total += number);
            }

            Assert.Equal(new[] { "'abc' is not a number" }, log.ToArray());
            Assert.Equal(25, total);
        }
    }
}