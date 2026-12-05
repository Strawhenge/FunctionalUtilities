using System;

namespace FunctionalUtilities
{
    public readonly partial struct ValueMaybe<T>
    {
        public static implicit operator ValueMaybe<T>(T value)
        {
            if (value == null)
                throw new ArgumentNullException(
                    nameof(value),
                    "Cannot convert null to a ValueMaybe. Use ValueMaybe.NotNull when the value might be null.");

            return new ValueMaybe<T>(value);
        }

        public static explicit operator T(ValueMaybe<T> maybe)
        {
            if (!maybe._hasSome)
                throw new InvalidCastException("Cannot cast from 'None'.");

            return maybe._value;
        }
    }
}