namespace Catalog.Domain.Dtos
{
    public sealed class BulkInsetDto
    {
        public string Title { get; init; } = default!;
        public string Author { get; init; } = default!;
        public string Publisher { get; init; } = default!;
        public string Category { get; init; } = default!;
        public string ISBN { get; init; } = default!;
        public string Description { get; init; } = default!;
        public int AvailableCopies { get; set; } = default!;
    }
}
