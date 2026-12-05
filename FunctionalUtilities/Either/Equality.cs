using System;
using System.Runtime.CompilerServices;

namespace FunctionalUtilities
{
    public abstract partial class Either<TLeft, TRight> : IEquatable<Either<TLeft, TRight>>
    {
        public bool Equals(Either<TLeft, TRight> other) => !ReferenceEquals(other, null) && EqualsCore(other);

        public override bool Equals(object obj) => obj is Either<TLeft, TRight> other && EqualsCore(other);

        public override int GetHashCode() => GetHashCodeCore();

        public static bool operator ==(Either<TLeft, TRight> left, Either<TLeft, TRight> right) =>
            ReferenceEquals(left, right) || (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(Either<TLeft, TRight> left, Either<TLeft, TRight> right) => !(left == right);

        // Left and Right override these to compare by side and value. The defaults keep
        // reference equality for any subclass outside the library.
        internal virtual bool EqualsCore(Either<TLeft, TRight> other) => ReferenceEquals(this, other);

        internal virtual int GetHashCodeCore() => RuntimeHelpers.GetHashCode(this);
    }
}