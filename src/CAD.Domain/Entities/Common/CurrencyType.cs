// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities;

/// <summary>
/// Represents a type of currency with a specific code.
/// </summary>
public record CurrencyType
{
    /// <summary>
    /// Represents the US Dollar currency type.
    /// </summary>
    public static readonly CurrencyType Usd = new("USD");

    /// <summary>
    /// Represents the Euro currency type.
    /// </summary>
    public static readonly CurrencyType Eur = new("EUR");

    /// <summary>
    /// Represents the absence of a currency type.
    /// </summary>
    public static readonly CurrencyType None = new(string.Empty);

    /// <summary>
    /// Gets a collection of all defined currency types.
    /// </summary>
    public static readonly IReadOnlyCollection<CurrencyType> All = new[]
    {
       Usd,
       Eur
    };

    /// <summary>
    /// Gets the currency code.
    /// </summary>
    public string? Code { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CurrencyType"/> record with the specified code.
    /// </summary>
    /// <param name="code">The currency code.</param>
    private CurrencyType(string code) => code = code.ToUpper();

    /// <summary>
    /// Retrieves a <see cref="CurrencyType"/> instance based on the provided currency code.
    /// </summary>
    /// <param name="code">The currency code to look up.</param>
    /// <returns>
    /// A <see cref="CurrencyType"/> instance matching the provided code.
    /// </returns>
    /// <exception cref="ApplicationException">
    /// Thrown if the provided currency code does not match any defined currency type.
    /// </exception>
    public static CurrencyType FromCode(string code)
    {
        return All.FirstOrDefault(c => c.Code == code.ToUpper())
            ?? throw new ApplicationException("Currency type is not valid.");
    }
}
