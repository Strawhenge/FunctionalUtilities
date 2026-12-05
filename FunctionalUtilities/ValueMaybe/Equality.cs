using System;
using System.Collections.Generic;

namespace FunctionalUtilities
{
    public readonly partial struct ValueMaybe<T> : IEquatable<ValueMaybe<T>>
    {
        public bool Equals(ValueMaybe<T> other) =>
            _hasSome == other._hasSome &&
            (!_hasSome || EqualityComparer<T>.Default.Equals(_value, other._value));

        public override bool Equals(object obj) => obj is ValueMaybe<T> other && Equals(other);

        public override int GetHashCode() => _hasSome
            ? EqualityComparer<T>.Default.GetHashCode(_value)
            : 0;

        public static bool operator ==(ValueMaybe<T> left, ValueMaybe<T> right) => left.Equals(right);

        public static bool operator !=(ValueMaybe<T> left, ValueMaybe<T> right) => !left.Equals(right);
    }
}