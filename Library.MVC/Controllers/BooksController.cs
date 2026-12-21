using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Controllers;

public class BooksController : Controller
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books.Include(book => book.Author).OrderBy(book => book.Title).ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var book = await _context.Books.Include(item => item.Author).FirstOrDefaultAsync(item => item.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    public async Task<IActionResult> Create()
    {
        await FillAuthorsAsync();
        return View(new BookModel { Id = Guid.NewGuid() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookModel book)
    {
        if (!ModelState.IsValid)
        {
            await FillAuthorsAsync();
            return View(book);
        }

        if (book.Id == Guid.Empty)
        {
            book.Id = Guid.NewGuid();
        }

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        await FillAuthorsAsync();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, BookModel book)
    {
        if (id != book.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await FillAuthorsAsync();
            return View(book);
        }

        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var book = await _context.Books.Include(item => item.Author).FirstOrDefaultAsync(item => item.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is not null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task FillAuthorsAsync()
    {
        var authors = await _context.Authors
            .OrderBy(author => author.LastName)
            .Select(author => new { author.Id, Name = author.FirstName + " " + author.LastName })
            .ToListAsync();
        ViewBag.AuthorId = new SelectList(authors, "Id", "Name");
    }
}
