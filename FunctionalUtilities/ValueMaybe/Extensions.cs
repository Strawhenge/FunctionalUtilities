using System;
using System.Collections.Generic;

namespace FunctionalUtilities
{
    public static class ValueMaybeExtensions
    {
        public static T? ToNullable<T>(this ValueMaybe<T> maybe) where T : struct =>
            maybe.HasSome(out var value)
                ? value
                : (T?)null;

        public static ValueMaybe<T> ToValueMaybe<T>(this T? obj) where T : struct =>
            obj.HasValue
                ? ValueMaybe.Some(obj.Value)
                : ValueMaybe.None<T>();

        public static ValueMaybe<T> Flatten<T>(this ValueMaybe<ValueMaybe<T>> maybe) =>
            maybe.HasSome(out var inner)
                ? inner
                : ValueMaybe.None<T>();

        public static ValueMaybe<T> ToValueMaybe<T>(this Maybe<T> maybe)
        {
            if (maybe == null)
                throw new ArgumentNullException(nameof(maybe));

            return maybe.HasSome(out var value)
                ? ValueMaybe.Some(value)
                : ValueMaybe.None<T>();
        }

        public static Maybe<T> ToMaybe<T>(this ValueMaybe<T> maybe) =>
            maybe.HasSome(out var value)
                ? Maybe.Some(value)
                : Maybe.None<T>();

        public static IEnumerable<T> WhereSome<T>(this IEnumerable<ValueMaybe<T>> enumerable)
        {
            if (enumerable == null)
                throw new ArgumentNullException(nameof(enumerable));

            return Enumerate();

            IEnumerable<T> Enumerate()
            {
                foreach (var maybe in enumerable)
                {
                    if (maybe.HasSome(out var value))
                        yield return value;
                }
            }
        }
    }
}