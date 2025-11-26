// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities;

/// <summary>
/// Represents a currency with an amount and a specific currency type.
/// </summary>
public record Currency(decimal Amount, CurrencyType CurrencyType)
{
    /// <summary>
    /// Adds two currencies together. Both currencies must have the same currency type.
    /// </summary>
    /// <param name="left">The first currency.</param>
    /// <param name="right">The second currency.</param>
    /// <returns>A new currency representing the sum of the two currencies.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the currency types are not the same.</exception>
    public static Currency operator +(Currency left, Currency right)
    {
        if (left.CurrencyType != right.CurrencyType)
        {
            throw new ArgumentNullException("Currency type must be the same.");
        }

        return new Currency(left.Amount + right.Amount, left.CurrencyType);
    }

    /// <summary>
    /// Gets a currency with zero amount and no specific currency type.
    /// </summary>
    /// <returns>A currency with zero amount and no specific currency type.</returns>
    public static Currency Zero() => new(0, CurrencyType.None);

    /// <summary>
    /// Gets a currency with zero amount and the specified currency type.
    /// </summary>
    /// <param name="currencyType">The currency type.</param>
    /// <returns>A currency with zero amount and the specified currency type.</returns>
    public static Currency Zero(CurrencyType currencyType) => new(0, currencyType);

    /// <summary>
    /// Determines whether the currency amount is zero.
    /// </summary>
    /// <returns>True if the currency amount is zero; otherwise, false.</returns>
    public bool IsZero() => this == Zero(CurrencyType);
}
