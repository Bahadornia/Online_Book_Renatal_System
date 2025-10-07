using Catalog.Domain.Dtos;
using Catalog.Domain.Models.BookAggregate.Entities;

namespace Catalog.Domain.IRepositories
{
    public interface ICategoryRepository
    {
        void Add(CategoryDto publisher);
        Task BulkInsert(List<Category> categories, CancellationToken ct);
        Task<IReadOnlyCollection<Category>> GetAll(string term, CancellationToken ct);
    }
}
