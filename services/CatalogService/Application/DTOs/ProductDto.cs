namespace CatalogService.Application.DTOs;

/// <summary>Read model returned to API consumers.</summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public int Stock { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Payload for creating a new product.</summary>
public class CreateProductDto
{
    /// <summary>Display name. Required.</summary>
    public string Name { get; set; } = "";

    /// <summary>Category (e.g. Electronics, Books).</summary>
    public string Category { get; set; } = "";

    /// <summary>Short description.</summary>
    public string Description { get; set; } = "";

    /// <summary>Initial stock quantity. Must be >= 0.</summary>
    public int Stock { get; set; }

    /// <summary>Unit price. Must be > 0.</summary>
    public decimal Price { get; set; }
}

/// <summary>Payload for updating an existing product.</summary>
public class UpdateProductDto
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public int Stock { get; set; }
    public decimal Price { get; set; }
}

/// <summary>Query parameters for filtering the product list.</summary>
public class ProductFilterDto
{
    /// <summary>Filter by name (partial, case-insensitive).</summary>
    public string? Name { get; set; }

    /// <summary>Filter by category (exact, case-insensitive).</summary>
    public string? Category { get; set; }

    /// <summary>Minimum price (inclusive).</summary>
    public decimal? MinPrice { get; set; }

    /// <summary>Maximum price (inclusive).</summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>When true, returns only products with Stock > 0.</summary>
    public bool? InStock { get; set; }
}
