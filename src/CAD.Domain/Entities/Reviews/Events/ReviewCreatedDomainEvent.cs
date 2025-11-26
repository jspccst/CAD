// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities.Events;

/// <summary>
/// Represents a domain event that is triggered when a review is created.
/// </summary>
public sealed record ReviewCreatedDomainEvent(Guid Id) : IDomainEvent;
