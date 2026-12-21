using Library.Common.Models;
using Library.Common.Services;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly ICrudServiceAsync<Author> _authors;

    public AuthorsController(ICrudServiceAsync<Author> authors)
    {
        _authors = authors;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorResponse>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<Author> authors = page.HasValue && amount.HasValue
            ? await _authors.ReadAllAsync(page.Value, amount.Value)
            : await _authors.ReadAllAsync();

        return Ok(authors.Select(ToResponse));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuthorResponse>> GetById(Guid id)
    {
        try
        {
            var author = await _authors.ReadAsync(id);
            return Ok(ToResponse(author));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AuthorResponse>> Create([FromBody] AuthorCreateRequest request)
    {
        var author = new Author(request.FirstName, request.LastName, request.Country, request.PublishedBooksCount);
        await _authors.CreateAsync(author);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, ToResponse(author));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] AuthorUpdateRequest request)
    {
        try
        {
            await _authors.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        var author = new Author
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Country = request.Country,
            PublishedBooksCount = request.PublishedBooksCount
        };

        await _authors.UpdateAsync(author);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var author = await _authors.ReadAsync(id);
            await _authors.RemoveAsync(author);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private static AuthorResponse ToResponse(Author author)
    {
        return new AuthorResponse
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            Country = author.Country,
            PublishedBooksCount = author.PublishedBooksCount
        };
    }
}
