using System;
using System.Collections.Generic;

namespace FunctionalUtilities
{
    public static partial class ValueMaybeExtensions
    {
        public static ValueMaybe<T> ElementAtOrValueNone<T>(this IEnumerable<T> enumerable, int index)
        {
            if (enumerable == null)
                throw new ArgumentNullException(nameof(enumerable));

            if (index < 0) return ValueMaybe.None<T>();

            switch (enumerable)
            {
                case IList<T> list:
                    return index < list.Count
                        ? SomeElement(list[index], nameof(enumerable))
                        : ValueMaybe.None<T>();
                case IReadOnlyList<T> readOnlyList:
                    return index < readOnlyList.Count
                        ? SomeElement(readOnlyList[index], nameof(enumerable))
                        : ValueMaybe.None<T>();
            }

            var currentIndex = 0;

            foreach (var element in enumerable)
            {
                if (currentIndex == index)
                    return SomeElement(element, nameof(enumerable));

                currentIndex++;
            }

            return ValueMaybe.None<T>();
        }

        public static ValueMaybe<T> FirstOrValueNone<T>(this IEnumerable<T> enumerable) =>
            enumerable.FirstOrValueNone(_ => true);

        public static ValueMaybe<T> FirstOrValueNone<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate)
        {
            if (enumerable == null)
                throw new ArgumentNullException(nameof(enumerable));

            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            foreach (var element in enumerable)
            {
                if (predicate(element))
                    return SomeElement(element, nameof(enumerable));
            }

            return ValueMaybe.None<T>();
        }

        public static ValueMaybe<T> SingleOrValueNone<T>(this IEnumerable<T> enumerable) =>
            enumerable.SingleOrValueNone(_ => true);

        public static ValueMaybe<T> SingleOrValueNone<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate)
        {
            if (enumerable == null)
                throw new ArgumentNullException(nameof(enumerable));

            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            var found = false;
            var match = default(T);

            foreach (var element in enumerable)
            {
                if (!predicate(element))
                    continue;

                if (found)
                    throw new InvalidOperationException("Sequence contains more than one matching element.");

                found = true;
                match = element;
            }

            return found
                ? SomeElement(match, nameof(enumerable))
                : ValueMaybe.None<T>();
        }

        static ValueMaybe<T> SomeElement<T>(T element, string paramName)
        {
            if (element == null)
                throw new ArgumentNullException(
                    paramName,
                    "The element found in the sequence is null. A ValueMaybe cannot hold null.");

            return ValueMaybe.Some(element);
        }
    }
}