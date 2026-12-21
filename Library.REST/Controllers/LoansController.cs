using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController : ControllerBase
{
    private readonly LibraryContext _context;

    public LoansController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<IActionResult> GetAll()
    {
        var loans = await _context.Loans
            .AsNoTracking()
            .Select(loan => new
            {
                loan.Id,
                loan.ReaderId,
                loan.BookId,
                loan.BorrowedAt,
                loan.ReturnedAt
            })
            .ToListAsync();

        return Ok(loans);
    }

    [HttpPost]
    [Authorize(Roles = "Reader,Librarian,Admin")]
    public async Task<IActionResult> Create([FromBody] LoanCreateRequest request)
    {
        var book = await _context.Books.FindAsync(request.BookId);
        var reader = await _context.Readers.FindAsync(request.ReaderId);
        if (book is null || reader is null)
        {
            return NotFound(new { message = "Книгу або читача не знайдено." });
        }

        if (book.AvailableCopies <= 0)
        {
            return Conflict(new { message = "Немає доступних примірників." });
        }

        book.AvailableCopies--;
        reader.BorrowedBooksCount++;
        var loan = new LoanModel
        {
            Id = Guid.NewGuid(),
            BookId = book.Id,
            ReaderId = reader.Id,
            BorrowedAt = DateTime.UtcNow
        };
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        return Created($"/api/loans/{loan.Id}", new
        {
            loan.Id,
            loan.ReaderId,
            loan.BookId,
            loan.BorrowedAt
        });
    }
}
