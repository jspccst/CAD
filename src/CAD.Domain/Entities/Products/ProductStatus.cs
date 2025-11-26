// Copyright (c) JCG. All Rights Reserved.

namespace CAD.Domain.Entities;

/// <summary>
/// Represents the status of a product.
/// </summary>
public enum ProductStatus
{
    /// <summary>
    /// The product is available for purchase.
    /// </summary>
    Available,

    /// <summary>
    /// The product is currently out of stock.
    /// </summary>
    OutOfStock,

    /// <summary>
    /// The product has been discontinued and is no longer available.
    /// </summary>
    Discontinued,

    /// <summary>
    /// The product is on backorder and will be available soon.
    /// </summary>
    Backordered
}
