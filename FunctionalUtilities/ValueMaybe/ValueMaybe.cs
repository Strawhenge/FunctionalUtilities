using System;
using System.Collections.Generic;
using System.Linq;

namespace FunctionalUtilities
{
    public readonly partial struct ValueMaybe<T>
    {
        readonly T _value;
        readonly bool _hasSome;

        internal ValueMaybe(T value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            _value = value;
            _hasSome = true;
        }

        public ValueMaybe<T> Do(Action<T> action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            if (_hasSome)
                action(_value);

            return this;
        }

        public ValueMaybe<TNew> Map<TNew>(Func<T, TNew> mapping)
        {
            if (mapping == null)
                throw new ArgumentNullException(nameof(mapping));

            if (!_hasSome)
                return default;

            var result = mapping(_value);

            if (result == null)
                throw new ArgumentNullException(
                    nameof(mapping),
                    "The mapping function returned null. A ValueMaybe cannot hold null. " +
                    "To map to a value that might be null, return ValueMaybe.NotNull(...) and call Flatten().");

            return new ValueMaybe<TNew>(result);
        }

        public ValueMaybe<T> Where(Func<T, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            return _hasSome && predicate(_value) ? this : default;
        }

        public ValueMaybe<T> Combine(Func<ValueMaybe<T>> combineWith)
        {
            if (combineWith == null)
                throw new ArgumentNullException(nameof(combineWith));

            return _hasSome ? this : combineWith();
        }

        public bool HasSome() => _hasSome;

        public bool HasSome(out T value)
        {
            value = _value;
            return _hasSome;
        }

        public bool WhereHas(Func<T, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            return _hasSome && predicate(_value);
        }

        public T Reduce(Func<T> fallback)
        {
            if (fallback == null)
                throw new ArgumentNullException(nameof(fallback));

            return _hasSome ? _value : fallback();
        }

        public T Reduce(T fallback) => _hasSome ? _value : fallback;

        public IEnumerable<T> AsEnumerable() => _hasSome
            ? new[] { _value }
            : Enumerable.Empty<T>();
    }
}