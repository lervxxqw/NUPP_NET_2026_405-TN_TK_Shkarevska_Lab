using System.Collections;
using Library.Common.Models;
using Library.Common.Services;
using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Services;

public class AuthorCrudServiceAsync : ICrudServiceAsync<Author>
{
    private readonly LibraryContext _context;
    private readonly IRepository<AuthorModel> _repository;

    public AuthorCrudServiceAsync(LibraryContext context, IRepository<AuthorModel> repository)
    {
        _context = context;
        _repository = repository;
    }

    public async Task CreateAsync(Author element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        await _repository.AddAsync(ToModel(element));
        await SaveAsync();
    }

    public async Task<Author> ReadAsync(Guid id)
    {
        var model = await _repository.GetByIdAsync(id);
        if (model is null)
        {
            throw new KeyNotFoundException($"Автора з Id {id} не знайдено.");
        }

        return ToDomain(model);
    }

    public async Task<IEnumerable<Author>> ReadAllAsync()
    {
        var models = await _repository.GetAllAsync();
        return models.Select(ToDomain).ToList();
    }

    public async Task<IEnumerable<Author>> ReadAllAsync(int page, int amount)
    {
        if (page < 1 || amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Параметри пагінації мають бути більшими за 0.");
        }

        var models = await _context.Authors
            .AsNoTracking()
            .OrderBy(author => author.LastName)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToListAsync();

        return models.Select(ToDomain).ToList();
    }

    public async Task UpdateAsync(Author element)
    {
        ArgumentNullException.ThrowIfNull(element);
        var existing = await _context.Authors.FindAsync(element.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Автора з Id {element.Id} не знайдено.");
        }

        existing.FirstName = element.FirstName;
        existing.LastName = element.LastName;
        existing.Country = element.Country;
        existing.PublishedBooksCount = element.PublishedBooksCount;
        await _repository.Update(existing);
        await SaveAsync();
    }

    public async Task RemoveAsync(Author element)
    {
        ArgumentNullException.ThrowIfNull(element);
        var existing = await _context.Authors.FindAsync(element.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Автора з Id {element.Id} не знайдено.");
        }

        await _repository.Delete(existing);
        await SaveAsync();
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }

    public IEnumerator<Author> GetEnumerator()
    {
        return ReadAllAsync().GetAwaiter().GetResult().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private static AuthorModel ToModel(Author author)
    {
        return new AuthorModel
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            Country = author.Country,
            PublishedBooksCount = author.PublishedBooksCount
        };
    }

    private static Author ToDomain(AuthorModel model)
    {
        return new Author
        {
            Id = model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Country = model.Country,
            PublishedBooksCount = model.PublishedBooksCount
        };
    }
}
