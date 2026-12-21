using Library.Infrastructure.Repositories;
using LiteDB;

namespace Library.Nosql;

public class LiteDbBookRepository : IRepository<BookDocument>, IDisposable
{
    private readonly LiteDatabase _database;
    private readonly ILiteCollection<BookDocument> _collection;

    public LiteDbBookRepository(string databasePath)
    {
        _database = new LiteDatabase(databasePath);
        _collection = _database.GetCollection<BookDocument>("books");
        _collection.EnsureIndex(book => book.Id, true);
    }

    public Task<BookDocument?> GetByIdAsync(Guid id)
    {
        return Task.FromResult<BookDocument?>(_collection.FindById(id));
    }

    public Task<IEnumerable<BookDocument>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<BookDocument>>(_collection.FindAll().ToList());
    }

    public Task AddAsync(BookDocument entity)
    {
        _collection.Insert(entity);
        return Task.CompletedTask;
    }

    public Task Update(BookDocument entity)
    {
        _collection.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(BookDocument entity)
    {
        _collection.Delete(entity.Id);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
