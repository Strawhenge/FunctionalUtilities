using System;

namespace FunctionalUtilities
{
    public abstract partial class Either<TLeft, TRight> : IEquatable<Either<TLeft, TRight>>
    {
        public bool Equals(Either<TLeft, TRight> other) => Equals((object)other);

        // Left and Right override these to compare by side and value.
        public override bool Equals(object obj) => base.Equals(obj);

        public override int GetHashCode() => base.GetHashCode();

        public static bool operator ==(Either<TLeft, TRight> left, Either<TLeft, TRight> right) =>
            ReferenceEquals(left, right) || (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(Either<TLeft, TRight> left, Either<TLeft, TRight> right) => !(left == right);
    }
}