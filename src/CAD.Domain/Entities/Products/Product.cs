// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities;

/// <summary>
/// Represents a product entity in the system.
/// </summary>
public sealed class Product : Entity
{
    /// <summary>
    /// Gets the name of the product.
    /// </summary>
    public string? Name { get; private set; }

    /// <summary>
    /// Gets the description of the product.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the category identifier of the product.
    /// </summary>
    public Category? Category { get; private set; }

    /// <summary>
    /// Gets the brand identifier of the product.
    /// </summary>
    public Brand? Brand { get; private set; }

    /// <summary>
    /// Gets the status of the product, indicating its availability or lifecycle state.  
    /// </summary>  
    public ProductStatus? Status { get; private set; }

    /// <summary>
    /// Gets the availability date range of the product.  
    /// </summary>  
    public DateRange? Availability { get; private set; }

    /// <summary>
    /// Gets the price of the product.
    /// </summary>
    public Currency? Price { get; private set; }

    /// <summary>  
    /// Gets the date and time when the product was created.  
    /// </summary>  
    public DateTime? CreatedAt { get; private set; }

    /// <summary>  
    /// Gets the date and time when the product was last updated.  
    /// </summary>  
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>  
    /// Gets the date and time when the product was deleted.  
    /// </summary>  
    public DateTime? DeletedAt { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Product"/> class.
    /// </summary>
    /// <param name="id">The unique identifier for the product.</param>
    /// <param name="name">The name of the product.</param>
    /// <param name="description">The description of the product.</param>
    /// <param name="category">The category of the product.</param>
    /// <param name="brand">The brand of the product.</param>
    /// <param name="price">The price of the product.</param>
    private Product(
        Guid id,
        string name,
        string description,
        Category category,
        Brand brand,
        Currency price
        ) : base(id)
    {
        Name = name;
        Description = description;
        Category = category;
        Brand = brand;
        Price = price;
    }

    /// <summary>
    /// Creates a new instance of the <see cref="Product"/> class.
    /// </summary>
    /// <param name="name">The name of the product.</param>
    /// <param name="description">The description of the product.</param>
    /// <param name="category">The category of the product.</param>
    /// <param name="brand">The brand of the product.</param>
    /// <param name="price">The price of the product.</param>
    /// <returns>A new <see cref="Product"/> instance.</returns>
    public static Product Create(
        string name,
        string description,
        Category category,
        Brand brand,
        Currency price
        )
    {
        var product = new Product(
            Guid.NewGuid(),
            name,
            description,
            category,
            brand,
            price
            );

        product.RaiseDomainEvent(new ProductCreatedDomainEvent(product.Id));

        return product;
    }
}
