using Catalog.Domain.Dtos;
using Catalog.Domain.IRepositories;
using Catalog.Domain.Models.BookAggregate.Entities;
using Catalog.Infrastructure.Data;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly CatalogDbContext _dbContext;

    public CategoryRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(CategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
        };
        _dbContext.Categories.Add(category);
    }

    public async Task BulkInsert(List<Category> categories, CancellationToken ct)
    {
        await _dbContext.BulkInsertOrUpdateAsync(categories, new BulkConfig
        {
            SetOutputIdentity = true
        }, null, null, ct);
    }

    public async Task<IReadOnlyCollection<Category>> GetAll(string term, CancellationToken ct)
    {
        List<Category> categories;
        if (!string.IsNullOrWhiteSpace(term))
        {
            categories = await _dbContext.Categories.Where(c => c.Name.Contains(term)).AsNoTracking().ToListAsync(ct);
        }
        else
        {
            categories = await _dbContext.Categories.AsNoTracking().ToListAsync(ct);

        }
        return categories.AsReadOnly();
    }
}
