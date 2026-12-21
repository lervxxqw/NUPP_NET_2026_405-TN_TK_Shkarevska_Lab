using Library.Common.Models;
using Library.Common.Services;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly ICrudServiceAsync<Book> _books;

    public BooksController(ICrudServiceAsync<Book> books)
    {
        _books = books;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<Book> books = page.HasValue && amount.HasValue
            ? await _books.ReadAllAsync(page.Value, amount.Value)
            : await _books.ReadAllAsync();

        return Ok(books.Select(ToResponse));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookResponse>> GetById(Guid id)
    {
        try
        {
            var book = await _books.ReadAsync(id);
            return Ok(ToResponse(book));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<ActionResult<BookResponse>> Create([FromBody] BookCreateRequest request)
    {
        var book = new Book(request.Title, request.Isbn, request.PageCount, request.PublicationYear, request.Price, request.AvailableCopies)
        {
            AuthorId = request.AuthorId
        };

        await _books.CreateAsync(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, ToResponse(book));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] BookUpdateRequest request)
    {
        try
        {
            await _books.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        var book = new Book
        {
            Id = id,
            Title = request.Title,
            Isbn = request.Isbn,
            PageCount = request.PageCount,
            PublicationYear = request.PublicationYear,
            Price = request.Price,
            AvailableCopies = request.AvailableCopies,
            AuthorId = request.AuthorId
        };

        await _books.UpdateAsync(book);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var book = await _books.ReadAsync(id);
            await _books.RemoveAsync(book);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private static BookResponse ToResponse(Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PageCount = book.PageCount,
            PublicationYear = book.PublicationYear,
            Price = book.Price,
            AvailableCopies = book.AvailableCopies,
            AuthorId = book.AuthorId
        };
    }
}
