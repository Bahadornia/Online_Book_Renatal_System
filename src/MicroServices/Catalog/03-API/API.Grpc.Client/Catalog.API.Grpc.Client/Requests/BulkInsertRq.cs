using ProtoBuf;

namespace Catalog.API.Grpc.Client.Requests;

[ProtoContract]
public sealed class BulkInsertRq
{
    [ProtoMember(1)]
    public List<BookRq> Books { get; set; } = default!;
}

[ProtoContract]
public class BookRq
{
    [ProtoMember(1)]
    public string Title { get; init; } = default!;
    [ProtoMember(2)]
    public string Author { get; init; } = default!;
    [ProtoMember(3)]
    public string Publisher { get; init; } = default!;
    [ProtoMember(4)]
    public string Category { get; init; } = default!;
    [ProtoMember(5)]
    public string ISBN { get; init; } = default!;
    [ProtoMember(6)]
    public string Description { get; init; } = default!;
    [ProtoMember(7)]
    public int AvailableCopies { get; set; } = default!;

}