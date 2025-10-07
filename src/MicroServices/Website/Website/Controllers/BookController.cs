using Catalog.API.Grpc.Client.Logics;
using Catalog.API.Grpc.Client.Requests;
using ExcelDataReader;
using HashidsNet;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text;
using Website.Dtos;
using Website.Models;

namespace Website.Controllers;

[Authorize(Roles = "admin")]
public class BookController : Controller
{
    private readonly IMapper _mapper;
    private readonly IBookGrpcService _bookService;
    private readonly IHashids _hashIds;

    public BookController(IMapper mapper, IBookGrpcService bookService, IHashids hashIds)
    {
        _mapper = mapper;
        _bookService = bookService;
        _hashIds = hashIds;
    }

    public IActionResult AddBook()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBook([FromForm] BookViewModel book, CancellationToken ct)
    {
        int publisherId;
        int categoryId;
        if (!ModelState.IsValid)
        {
            return View("AddBook", book);
        }

        var addBookRq = _mapper.Map<AddBookRq>(book);

        addBookRq.PublisherName = book.PublisherName;
        addBookRq.CategoryName = book.CategoryName;
        await _bookService.AddBook(addBookRq, ct);
        return Redirect("/Home/Index");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBook([FromForm] string bookId, CancellationToken ct)
    {
        var id = _hashIds.DecodeLong(bookId);

        var deleteBookRq = new DeleteBookRq
        {
            BookId = id[0]
        };
        await _bookService.DeleteBook(deleteBookRq, ct);
        return Ok(bookId);
    }
    [HttpPost("BulkInsert")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkInsert(BulkInsertViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)

        {
            return PartialView("_BulkInsert", model);
        }

        var data = await ReadExcelFileAsync(model.File.OpenReadStream());
        var dataTable = data.Tables[0];

        var rows = dataTable.AsEnumerable().Select(row =>

            new BulkInsertDto
            {
                Title = row.Field<string>("Title"),
                Author = row.Field<string>("Author"),
                AvailableCopies = (int)row.Field<double>("AvailableCopies"),
                Publisher = row.Field<string>("Publisher"),
                Category = row.Field<string>("Category"),
                Description = row.Field<string>("Description"),
                ISBN = row.Field<double>("ISBN").ToString(),

            }).ToList();

        var bulkInsertRq = new BulkInsertRq
        {
            Books = _mapper.Map<List<BookRq>>(rows),
        };

        await _bookService.BulkInsert(bulkInsertRq, ct);
        return Created();
    }

    private static async Task<DataSet> ReadExcelFileAsync(Stream fileStream)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using (var reader = ExcelReaderFactory.CreateReader(fileStream))
        {
            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });

            return result;
        }
    }

    
}