using System;
using System.Collections.Generic;

namespace FunctionalUtilities
{
    public abstract partial class Maybe<T> : IEquatable<Maybe<T>>
    {
        public bool Equals(Maybe<T> other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (ReferenceEquals(other, null))
                return false;

            var hasSome = HasSome(out var value);
            var otherHasSome = other.HasSome(out var otherValue);

            return hasSome == otherHasSome &&
                   (!hasSome || EqualityComparer<T>.Default.Equals(value, otherValue));
        }

        public override bool Equals(object obj) => obj is Maybe<T> other && Equals(other);

        public override int GetHashCode() => HasSome(out var value)
            ? EqualityComparer<T>.Default.GetHashCode(value)
            : 0;

        public static bool operator ==(Maybe<T> left, Maybe<T> right) =>
            ReferenceEquals(left, right) || (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(Maybe<T> left, Maybe<T> right) => !(left == right);
    }
}