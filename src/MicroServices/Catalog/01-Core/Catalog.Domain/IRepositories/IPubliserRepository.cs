using Catalog.Domain.Dtos;
using Catalog.Domain.Models.BookAggregate.Entities;

namespace Catalog.Domain.IRepositories
{
    public interface IPubliserRepository
    {
        void Add(PublisherDto publisher);
        Task BulkInsert(List<Publisher> publishers, CancellationToken ct);
        Task<IReadOnlyCollection<Publisher>> GetAll(string term, CancellationToken ct);
    }
}
