using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Infrastructure.Persistence;

public class ProductRepository(CatalogDbContext db) : IProductRepository
{
    public async Task<List<Product>> GetAllAsync(ProductFilterDto filter)
    {
        var query = db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(p => p.Name.ToLower().Contains(filter.Name.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Category))
            query = query.Where(p => p.Category.ToLower() == filter.Category.ToLower());

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        if (filter.InStock.HasValue)
            query = filter.InStock.Value
                ? query.Where(p => p.Stock > 0)
                : query.Where(p => p.Stock == 0);

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product> AddAsync(Product product)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    public Task UpdateAsync(Product product)
    {
        db.Products.Update(product);
        return db.SaveChangesAsync();
    }

    public Task DeleteAsync(Product product)
    {
        db.Products.Remove(product);
        return db.SaveChangesAsync();
    }
}
