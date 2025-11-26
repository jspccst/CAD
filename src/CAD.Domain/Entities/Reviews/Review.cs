// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities.Reviews;

/// <summary>
/// Represents a review for a product.
/// </summary>
public sealed class Review : Entity
{
    /// <summary>
    /// Gets the unique identifier for the product being reviewed.
    /// </summary>
    public Guid ProductId { get; private set; }

    /// <summary>
    /// Gets the rating of the review.
    /// </summary>
    public int Rating { get; private set; }

    /// <summary>
    /// Gets the comment of the review.
    /// </summary>
    public string? Comment { get; private set; }

    /// <summary>
    /// Gets the date and time when the review was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the date and time when the review was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Review"/> class.
    /// </summary>
    /// <param name="id">The unique identifier for the review.</param>
    /// <param name="productId">The unique identifier for the product being reviewed.</param>
    /// <param name="rating">The rating of the review.</param>
    /// <param name="comment">The comment of the review.</param>
    /// <param name="createdAt">The date and time when the review was created.</param>
    /// <param name="updatedAt">The date and time when the review was last updated.</param>
    private Review(
        Guid id,
        Guid productId,
        int rating,
        string comment,
        DateTime createdAt,
        DateTime updatedAt
        ) : base(id)
    {
        ProductId = productId;
        Rating = rating;
        Comment = comment;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>
    /// Creates a new instance of the <see cref="Review"/> class.
    /// </summary>
    /// <param name="productId">The unique identifier for the product being reviewed.</param>
    /// <param name="rating">The rating of the review.</param>
    /// <param name="comment">The comment of the review.</param>
    /// <param name="createdAt">The date and time when the review was created.</param>
    /// <param name="updatedAt">The date and time when the review was last updated.</param>
    /// <returns>A new instance of the <see cref="Review"/> class.</returns>
    public static Review Create(
       Guid productId,
       int rating,
       string comment,
       DateTime createdAt,
       DateTime updatedAt)
    {
        var review = new Review(
            Guid.NewGuid(),
            productId,
            rating,
            comment,
            createdAt,
            updatedAt
            );

        review.RaiseDomainEvent(new ReviewCreatedDomainEvent(review.Id));

        return review;
    }
}
