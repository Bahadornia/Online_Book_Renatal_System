using Catalog.Domain.Dtos;
using Framework.CQRS;

namespace Catalog.ApplicationServices.Queries;

public record GetAllBookQuery(AgGridRequestDto AgGridRequest) : IQuery<AllBooksDto>;

