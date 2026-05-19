namespace CatalogService.Domain.Entities;

/// <summary>Represents a product in the catalog.</summary>
public class Product
{
    public int Id { get; set; }

    /// <summary>Display name of the product.</summary>
    public string Name { get; set; } = "";

    /// <summary>Category the product belongs to (e.g. Electronics, Clothing).</summary>
    public string Category { get; set; } = "";

    /// <summary>Short description of the product.</summary>
    public string Description { get; set; } = "";

    /// <summary>Current stock quantity.</summary>
    public int Stock { get; set; }

    /// <summary>Unit price in USD.</summary>
    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
