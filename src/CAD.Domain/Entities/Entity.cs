// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities;

/// <summary>
/// Represents the base class for all entities in the domain.
/// </summary>
public abstract class Entity : IEntity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Gets or sets the unique identifier for the entity.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Entity"/> class with the specified unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the entity.</param>
    public Entity(Guid id) => Id = id;

    /// <summary>
    /// Gets the domain events associated with the entity.
    /// </summary>
    public IReadOnlyList<IDomainEvent> GetDomainEvents => _domainEvents.ToList();

    /// <summary>
    /// Clears all domain events associated with the entity.
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Raises a domain event and adds it to the list of domain events.
    /// </summary>
    /// <param name="domainEvent">The domain event to raise.</param>
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
