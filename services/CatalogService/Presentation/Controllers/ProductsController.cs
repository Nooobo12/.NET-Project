using CatalogService.Application.DTOs;
using CatalogService.Application.Services;
using CatalogService.Infrastructure.Caching;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Presentation.Controllers;

/// <summary>Manages the product catalog.</summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductsController(ProductService productService, RedisCacheService cache) : ControllerBase
{
    private const string CacheAll = "products:all";

    /// <summary>Returns all products, with optional filtering.</summary>
    /// <param name="filter">Optional query parameters: name, category, minPrice, maxPrice, inStock.</param>
    /// <returns>List of matching products.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilterDto filter)
    {
        bool isFiltered = filter.Name != null || filter.Category != null ||
                          filter.MinPrice != null || filter.MaxPrice != null || filter.InStock != null;

        if (!isFiltered)
        {
            var cached = await cache.GetAsync<List<ProductDto>>(CacheAll);
            if (cached != null) return Ok(cached);
        }

        var products = await productService.GetAllAsync(filter);

        if (!isFiltered)
            await cache.SetAsync(CacheAll, products);

        return Ok(products);
    }

    /// <summary>Returns a single product by its ID.</summary>
    /// <param name="id">The product ID.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var cacheKey = $"products:{id}";
        var cached = await cache.GetAsync<ProductDto>(cacheKey);
        if (cached != null) return Ok(cached);

        var product = await productService.GetByIdAsync(id);
        if (product == null) return NotFound();

        await cache.SetAsync(cacheKey, product);
        return Ok(product);
    }

    /// <summary>Creates a new product. Requires Admin role.</summary>
    /// <param name="dto">Product creation payload.</param>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var product = await productService.CreateAsync(dto);
        await cache.RemoveAsync(CacheAll);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>Updates an existing product. Requires Admin role.</summary>
    /// <param name="id">The product ID to update.</param>
    /// <param name="dto">Updated product data.</param>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var product = await productService.UpdateAsync(id, dto);
        await cache.RemoveManyAsync(CacheAll, $"products:{id}");
        return Ok(product);
    }

    /// <summary>Deletes a product by ID. Requires Admin role.</summary>
    /// <param name="id">The product ID to delete.</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(int id)
    {
        await productService.DeleteAsync(id);
        await cache.RemoveManyAsync(CacheAll, $"products:{id}");
        return NoContent();
    }
}
