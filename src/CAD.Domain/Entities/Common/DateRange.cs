// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities;

/// <summary>
/// Represents a range of dates with a start and end date.
/// </summary>
public sealed record DateRange
{
    /// <summary>
    /// Gets the start date of the range.
    /// </summary>
    public DateOnly? Start { get; init; }

    /// <summary>
    /// Gets the end date of the range.
    /// </summary>
    public DateOnly? End { get; init; }

    /// <summary>
    /// Gets the duration of the date range in days. Returns 0 if either start or end date is null.
    /// </summary>
    public int DurationInDays => End.HasValue && Start.HasValue
        ? End.Value.DayNumber - Start.Value.DayNumber
        : 0;

    /// <summary>
    /// Initializes a new instance of the <see cref="DateRange"/> class.
    /// </summary>
    private DateRange()
    { }

    /// <summary>
    /// Creates a new <see cref="DateRange"/> instance with the specified start and end dates.
    /// Throws an exception if the start date is after the end date.
    /// </summary>
    /// <param name="start">The start date of the range.</param>
    /// <param name="end">The end date of the range.</param>
    /// <returns>A new <see cref="DateRange"/> instance.</returns>
    /// <exception cref="ApplicationException">Thrown when the start date is after the end date.</exception>
    public static DateRange Create(DateOnly? start, DateOnly? end)
    {
        if (start > end)
        {
            throw new ApplicationException("Start date cannot be after end date.");
        }

        return new DateRange
        {
            Start = start,
            End = end
        };
    }
}
