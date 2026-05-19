using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Application.Services;
using CatalogService.Domain.Entities;
using Moq;
using Xunit;

namespace CatalogService.Tests;

/// <summary>
/// Unit tests for ProductService (Application layer).
/// Uses Moq to isolate from infrastructure (DB, Redis).
/// </summary>
public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock = new();

    private ProductService CreateService() => new(_repoMock.Object);

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidInput_ReturnsProductDto()
    {
        var dto = new CreateProductDto { Name = "Laptop", Category = "Electronics", Description = "Fast laptop", Price = 999.99m, Stock = 10 };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>()))
                 .ReturnsAsync((Product p) => { p.Id = 1; return p; });

        var result = await CreateService().CreateAsync(dto);

        Assert.Equal(1, result.Id);
        Assert.Equal("Laptop", result.Name);
        Assert.Equal("Electronics", result.Category);
        Assert.Equal(999.99m, result.Price);
        Assert.Equal(10, result.Stock);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsArgumentException()
    {
        var dto = new CreateProductDto { Name = "", Category = "Electronics", Price = 10m, Stock = 1 };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WhitespaceName_ThrowsArgumentException()
    {
        var dto = new CreateProductDto { Name = "   ", Category = "Electronics", Price = 10m, Stock = 1 };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ZeroPrice_ThrowsArgumentException()
    {
        var dto = new CreateProductDto { Name = "Widget", Category = "Tools", Price = 0m, Stock = 5 };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_NegativePrice_ThrowsArgumentException()
    {
        var dto = new CreateProductDto { Name = "Widget", Category = "Tools", Price = -1m, Stock = 5 };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_NegativeStock_ThrowsArgumentException()
    {
        var dto = new CreateProductDto { Name = "Widget", Category = "Tools", Price = 10m, Stock = -1 };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ZeroStock_Succeeds()
    {
        var dto = new CreateProductDto { Name = "Widget", Category = "Tools", Price = 10m, Stock = 0 };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>()))
                 .ReturnsAsync((Product p) => { p.Id = 5; return p; });

        var result = await CreateService().CreateAsync(dto);

        Assert.Equal(0, result.Stock);
    }

    // ── Update ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ValidInput_ReturnsUpdatedDto()
    {
        var existing = new Product { Id = 1, Name = "Old", Category = "A", Description = "Desc", Price = 5m, Stock = 2 };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        var dto = new UpdateProductDto { Name = "New", Category = "B", Description = "Updated", Price = 20m, Stock = 5 };
        var result = await CreateService().UpdateAsync(1, dto);

        Assert.Equal("New", result.Name);
        Assert.Equal(20m, result.Price);
        Assert.Equal(5, result.Stock);
    }

    [Fact]
    public async Task UpdateAsync_NonExistentId_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var dto = new UpdateProductDto { Name = "X", Category = "Y", Description = "Z", Price = 1m, Stock = 1 };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().UpdateAsync(999, dto));
    }

    [Fact]
    public async Task UpdateAsync_EmptyName_ThrowsArgumentException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1))
                 .ReturnsAsync(new Product { Id = 1, Name = "Old", Category = "A", Description = "D", Price = 5m, Stock = 1 });

        var dto = new UpdateProductDto { Name = "", Category = "A", Description = "D", Price = 5m, Stock = 1 };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().UpdateAsync(1, dto));
    }

    // ── Delete ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingProduct_CallsRepository()
    {
        var product = new Product { Id = 3, Name = "X", Category = "Y", Description = "Z", Price = 1m, Stock = 0 };
        _repoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(product);
        _repoMock.Setup(r => r.DeleteAsync(product)).Returns(Task.CompletedTask);

        await CreateService().DeleteAsync(3);

        _repoMock.Verify(r => r.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentId_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(404)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => CreateService().DeleteAsync(404));
    }

    // ── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsDto()
    {
        _repoMock.Setup(r => r.GetByIdAsync(2))
                 .ReturnsAsync(new Product { Id = 2, Name = "Book", Category = "Education", Description = "Good read", Price = 15m, Stock = 50 });

        var result = await CreateService().GetByIdAsync(2);

        Assert.NotNull(result);
        Assert.Equal(2, result!.Id);
        Assert.Equal("Book", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentProduct_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var result = await CreateService().GetByIdAsync(99);

        Assert.Null(result);
    }

    // ── GetAll ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<ProductFilterDto>()))
                 .ReturnsAsync(new List<Product>
                 {
                     new() { Id = 1, Name = "A", Category = "X", Description = "", Price = 1m, Stock = 1 },
                     new() { Id = 2, Name = "B", Category = "Y", Description = "", Price = 2m, Stock = 2 }
                 });

        var result = await CreateService().GetAllAsync(new ProductFilterDto());

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyList()
    {
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<ProductFilterDto>()))
                 .ReturnsAsync(new List<Product>());

        var result = await CreateService().GetAllAsync(new ProductFilterDto());

        Assert.Empty(result);
    }

    // ── DecreaseStock ────────────────────────────────────────────────────────

    [Fact]
    public async Task DecreaseStockAsync_SufficientStock_DecreasesCorrectly()
    {
        var product = new Product { Id = 1, Name = "X", Category = "Y", Description = "", Price = 1m, Stock = 10 };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        await CreateService().DecreaseStockAsync(1, 3);

        Assert.Equal(7, product.Stock);
        _repoMock.Verify(r => r.UpdateAsync(product), Times.Once);
    }

    [Fact]
    public async Task DecreaseStockAsync_InsufficientStock_ThrowsInvalidOperationException()
    {
        var product = new Product { Id = 1, Name = "X", Category = "Y", Description = "", Price = 1m, Stock = 2 };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateService().DecreaseStockAsync(1, 5));
    }

    [Fact]
    public async Task DecreaseStockAsync_UnknownProduct_DoesNotThrow()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        // Should silently return without throwing
        var ex = await Record.ExceptionAsync(() => CreateService().DecreaseStockAsync(999, 1));

        Assert.Null(ex);
    }
}
