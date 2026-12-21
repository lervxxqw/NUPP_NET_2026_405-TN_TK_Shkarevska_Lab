using System.Collections;
using Library.Common.Models;
using Library.Common.Services;
using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Services;

public class BookCrudServiceAsync : ICrudServiceAsync<Book>
{
    private readonly LibraryContext _context;
    private readonly IRepository<BookModel> _repository;

    public BookCrudServiceAsync(LibraryContext context, IRepository<BookModel> repository)
    {
        _context = context;
        _repository = repository;
    }

    public async Task CreateAsync(Book element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        await _repository.AddAsync(ToModel(element));
        await SaveAsync();
    }

    public async Task<Book> ReadAsync(Guid id)
    {
        var model = await _repository.GetByIdAsync(id);
        if (model is null)
        {
            throw new KeyNotFoundException($"Книгу з Id {id} не знайдено.");
        }

        return ToDomain(model);
    }

    public async Task<IEnumerable<Book>> ReadAllAsync()
    {
        var models = await _repository.GetAllAsync();
        return models.Select(ToDomain).ToList();
    }

    public async Task<IEnumerable<Book>> ReadAllAsync(int page, int amount)
    {
        if (page < 1 || amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Параметри пагінації мають бути більшими за 0.");
        }

        var models = await _context.Books
            .AsNoTracking()
            .OrderBy(book => book.Title)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToListAsync();

        return models.Select(ToDomain).ToList();
    }

    public async Task UpdateAsync(Book element)
    {
        ArgumentNullException.ThrowIfNull(element);
        var existing = await _context.Books.FindAsync(element.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Книгу з Id {element.Id} не знайдено.");
        }

        existing.Title = element.Title;
        existing.Isbn = element.Isbn;
        existing.PageCount = element.PageCount;
        existing.PublicationYear = element.PublicationYear;
        existing.Price = element.Price;
        existing.AvailableCopies = element.AvailableCopies;
        existing.AuthorId = element.AuthorId;
        await _repository.Update(existing);
        await SaveAsync();
    }

    public async Task RemoveAsync(Book element)
    {
        ArgumentNullException.ThrowIfNull(element);
        var existing = await _context.Books.FindAsync(element.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Книгу з Id {element.Id} не знайдено.");
        }

        await _repository.Delete(existing);
        await SaveAsync();
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }

    public IEnumerator<Book> GetEnumerator()
    {
        return ReadAllAsync().GetAwaiter().GetResult().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private static BookModel ToModel(Book book)
    {
        return new BookModel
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

    private static Book ToDomain(BookModel model)
    {
        return new Book
        {
            Id = model.Id,
            Title = model.Title,
            Isbn = model.Isbn,
            PageCount = model.PageCount,
            PublicationYear = model.PublicationYear,
            Price = model.Price,
            AvailableCopies = model.AvailableCopies,
            AuthorId = model.AuthorId
        };
    }
}
