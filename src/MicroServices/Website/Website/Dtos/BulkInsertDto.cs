namespace Website.Dtos
{
    public class BulkInsertDto
    {
        public string Title { get; init; } = default!;
        public string Author { get; init; } = default!;
        public string Publisher { get; init; } = default!;
        public string Category { get; init; } = default!;
        public string ISBN { get; init; }
        public string Description { get; init; } = default!;
        public int AvailableCopies { get; set; } = default!;
    }
}
