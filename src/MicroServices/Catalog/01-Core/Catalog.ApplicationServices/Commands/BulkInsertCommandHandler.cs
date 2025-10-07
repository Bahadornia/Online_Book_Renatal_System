using Catalog.Domain.IRepositories;
using Catalog.Domain.Models.BookAggregate.Entities;
using Catalog.Infrastructure.Data;
using Framework.CQRS;
using Framework.SnowFlake;
using MassTransit.Initializers;
using MediatR;

namespace Catalog.ApplicationServices.Commands;

internal sealed class BulkInsertCommandHandler : ICommandHandler<BulkInsertCommand>
{
    private readonly IBookRepository _bookRepository;
    private readonly ISnowFlakeService _snowFlake;
    private readonly IPubliserRepository _publisherRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly CatalogDbContext _dbContext;

    public BulkInsertCommandHandler(ISnowFlakeService snowFlake, IPubliserRepository publisherRepository, ICategoryRepository categoryRepository, IBookRepository bookRepository, CatalogDbContext dbContext)
    {
        _snowFlake = snowFlake;
        _publisherRepository = publisherRepository;
        _categoryRepository = categoryRepository;
        _bookRepository = bookRepository;
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(BulkInsertCommand request, CancellationToken ct)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);
        var distinctCategories = request.Books.Select(book => book.Category).Distinct();
        var distinctPublishers = request.Books.Select(book => book.Publisher).Distinct();
        var retrievedPublishers = await _publisherRepository.GetAll(string.Empty, ct);
        var retrievedCategories = await _categoryRepository.GetAll(string.Empty, ct);

        var dbPublishersNames = retrievedPublishers.Select(p=> p.Name).ToList();
        var dbCategoriesNames = retrievedCategories.Select(c=>c.Name).ToList();

        var newPublishers = distinctPublishers.Except(dbPublishersNames).Select(name => new Publisher { Name = name }).ToList();
        var newCategories = distinctCategories.Except(dbCategoriesNames).Select(name => new Category { Name = name }).ToList();

        //try
        //{
            if (newPublishers.Count > 0)
                await _publisherRepository.BulkInsert(newPublishers, ct);
            if (newCategories.Count > 0)
                await _categoryRepository.BulkInsert(newCategories, ct);

            var publisherDict = retrievedPublishers.ToDictionary(p => p.Name);
            var categoryDict = retrievedCategories.ToDictionary(c => c.Name);

            var books = request.Books.Select(book =>
            {
                var id = _snowFlake.CreateId();
                return Book.Create(id, book.Title, book.Author, publisherDict.TryGetValue(book.Publisher, out Publisher publisher) ? publisher.Id : null, categoryDict.TryGetValue(book.Category, out Category category) ? category.Id : null, book.ISBN, book.Description,book.ISBN, book.AvailableCopies);
            }).ToList();

            await _bookRepository.BulkInsert(books, ct);
            await transaction.CommitAsync(ct);
        //}
        //catch (Exception ex)
        //{
        //    await transaction.RollbackAsync(ct);
        //    throw;
        //}
        return Unit.Value;
    }
}
