// Copyright (c) JCG. All Rights Reserved.

#pragma warning disable IDE0040

namespace CAD.Domain.Entities;

/// <summary>
/// Represents a domain entity with a unique identifier.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for the entity.
    /// </summary>
    Guid Id { get; init; }
}
