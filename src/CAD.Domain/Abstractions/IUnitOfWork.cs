// Copyright (c) JCG. All Rights Reserved.

#pragma warning disable IDE0040

namespace CAD.Domain.Abstractions;

/// <summary>
/// Represents a unit of work that encapsulates changes to be saved to the database.
/// </summary>
public interface IUnitOfWork
{
	/// <summary>
	/// Saves all changes made within the unit of work asynchronously.
	/// </summary>
	/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
	/// <returns>The number of state entries written to the database.</returns>
	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
