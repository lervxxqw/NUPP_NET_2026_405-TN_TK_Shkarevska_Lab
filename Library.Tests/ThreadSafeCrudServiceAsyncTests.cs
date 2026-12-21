using Library.Common.Models;
using Library.Common.Services;

namespace Library.Tests;

public class ThreadSafeCrudServiceAsyncTests
{
    [Fact]
    public async Task CreateAndRead_ReturnsSameBook()
    {
        var service = CreateService();
        var book = Book.CreateNew();

        await service.CreateAsync(book);
        var loaded = await service.ReadAsync(book.Id);

        Assert.Equal(book.Id, loaded.Id);
        Assert.Equal(book.Title, loaded.Title);
    }

    [Fact]
    public async Task Update_ChangesStoredBook()
    {
        var service = CreateService();
        var book = new Book("Кобзар", "978-1", 300, 1840, 200m, 2);
        await service.CreateAsync(book);

        book.Price = 350m;
        await service.UpdateAsync(book);
        var loaded = await service.ReadAsync(book.Id);

        Assert.Equal(350m, loaded.Price);
    }

    [Fact]
    public async Task Remove_DeletesBook()
    {
        var service = CreateService();
        var book = Book.CreateNew();
        await service.CreateAsync(book);

        await service.RemoveAsync(book);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.ReadAsync(book.Id));
    }

    [Fact]
    public async Task ReadAllAsync_WithPagination_ReturnsRequestedPage()
    {
        var service = CreateService();
        for (var i = 0; i < 12; i++)
        {
            await service.CreateAsync(Book.CreateNew());
        }

        var page = (await service.ReadAllAsync(2, 5)).ToList();

        Assert.Equal(5, page.Count);
    }

    [Fact]
    public async Task SaveAndLoad_RestoresCollection()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"library-tests-{Guid.NewGuid():N}.json");
        var service = new ThreadSafeCrudServiceAsync<Book>(filePath);
        var book = new Book("Тіні забутих предків", "978-2", 180, 1911, 180m, 1);
        await service.CreateAsync(book);
        await service.SaveAsync();

        var restored = new ThreadSafeCrudServiceAsync<Book>(filePath);
        await restored.LoadAsync();
        var loaded = await restored.ReadAsync(book.Id);

        Assert.Equal(book.Title, loaded.Title);
        File.Delete(filePath);
    }

    [Fact]
    public async Task ParallelCreate_IsThreadSafe()
    {
        var service = CreateService();

        Parallel.For(0, 200, _ =>
        {
            service.CreateAsync(Book.CreateNew()).GetAwaiter().GetResult();
        });

        var all = await service.ReadAllAsync();
        Assert.Equal(200, all.Count());
    }

    private static ThreadSafeCrudServiceAsync<Book> CreateService()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"library-tests-{Guid.NewGuid():N}.json");
        return new ThreadSafeCrudServiceAsync<Book>(filePath);
    }
}
