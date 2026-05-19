using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Domain.Entities;

namespace CatalogService.Application.Services;

/// <summary>Application service encapsulating all product business logic.</summary>
public class ProductService(IProductRepository repo)
{
    /// <summary>Returns all products matching the given filter criteria.</summary>
    public async Task<List<ProductDto>> GetAllAsync(ProductFilterDto filter)
    {
        var products = await repo.GetAllAsync(filter);
        return products.Select(Map).ToList();
    }

    /// <summary>Returns a single product by ID, or null if not found.</summary>
    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await repo.GetByIdAsync(id);
        return product == null ? null : Map(product);
    }

    /// <summary>Creates a new product. Throws if price or stock is invalid.</summary>
    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Product name is required.");
        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");
        if (dto.Stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            Description = dto.Description.Trim(),
            Stock = dto.Stock,
            Price = dto.Price
        };

        var created = await repo.AddAsync(product);
        return Map(created);
    }

    /// <summary>Updates an existing product. Throws if not found or data is invalid.</summary>
    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Product {id} not found.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Product name is required.");
        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");
        if (dto.Stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        product.Name = dto.Name.Trim();
        product.Category = dto.Category.Trim();
        product.Description = dto.Description.Trim();
        product.Stock = dto.Stock;
        product.Price = dto.Price;

        await repo.UpdateAsync(product);
        return Map(product);
    }

    /// <summary>Deletes a product by ID. Throws if not found.</summary>
    public async Task DeleteAsync(int id)
    {
        var product = await repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Product {id} not found.");
        await repo.DeleteAsync(product);
    }

    /// <summary>
    /// Decreases stock by the given quantity. Used by the OrderCreated consumer.
    /// Throws if the product does not have sufficient stock.
    /// </summary>
    public async Task DecreaseStockAsync(int productId, int quantity)
    {
        var product = await repo.GetByIdAsync(productId);
        if (product == null) return;

        if (product.Stock < quantity)
            throw new InvalidOperationException(
                $"Insufficient stock for product {productId}. Available: {product.Stock}, requested: {quantity}.");

        product.Stock -= quantity;
        await repo.UpdateAsync(product);
    }

    private static ProductDto Map(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Category = p.Category,
        Description = p.Description,
        Stock = p.Stock,
        Price = p.Price,
        CreatedAt = p.CreatedAt
    };
}
