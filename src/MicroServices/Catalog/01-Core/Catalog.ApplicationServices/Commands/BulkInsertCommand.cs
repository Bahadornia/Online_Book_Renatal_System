using Catalog.Domain.Dtos;
using Framework.CQRS;

namespace Catalog.ApplicationServices.Commands;

public sealed record BulkInsertCommand(
   List<BulkInsetDto> Books
    ): ICommand;


