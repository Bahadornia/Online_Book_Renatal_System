using Catalog.Domain.Dtos;
using Framework.CQRS;

namespace Catalog.ApplicationServices.Queries;

public record GetPublishersQuery(string Term): IQuery<IReadOnlyCollection<PublisherDto>>;
