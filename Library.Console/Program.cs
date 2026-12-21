using Library.Common.Models;
using Library.Common.Services;
using Library.Infrastructure;
using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Nosql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var labRoot = FindLabRoot();
var dbPath = Path.Combine(labRoot, "library.db");
var nosqlPath = Path.Combine(labRoot, "library-nosql.db");
var connectionString = $"Data Source={dbPath}";

var services = new ServiceCollection();
services.AddLibraryInfrastructure(connectionString);
await using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();

var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
await context.Database.MigrateAsync();

var books = scope.ServiceProvider.GetRequiredService<ICrudServiceAsync<Book>>();
var authors = scope.ServiceProvider.GetRequiredService<IRepository<AuthorModel>>();
var readers = scope.ServiceProvider.GetRequiredService<IRepository<ReaderModel>>();
var librarians = scope.ServiceProvider.GetRequiredService<IRepository<LibrarianModel>>();
var loans = scope.ServiceProvider.GetRequiredService<IRepository<LoanModel>>();
var genres = scope.ServiceProvider.GetRequiredService<IRepository<GenreModel>>();

Console.WriteLine("=== Лабораторна робота №3. Entity Framework Core + SQLite ===");
Console.WriteLine($"База даних: {dbPath}");

if (!await context.Books.AnyAsync())
{
    var author = new AuthorModel
    {
        Id = Guid.NewGuid(),
        FirstName = "Тарас",
        LastName = "Шевченко",
        Country = "Україна",
        PublishedBooksCount = 2
    };
    await authors.AddAsync(author);

    var poetry = new GenreModel { Id = Guid.NewGuid(), Name = "Поезія" };
    var prose = new GenreModel { Id = Guid.NewGuid(), Name = "Проза" };
    await genres.AddAsync(poetry);
    await genres.AddAsync(prose);

    var reader = new ReaderModel
    {
        Id = Guid.NewGuid(),
        FirstName = "Валерія",
        LastName = "Шкаревська",
        BirthDate = new DateTime(2005, 4, 12),
        LibraryCardNumber = "LIB-1001",
        Email = "reader@example.com",
        BorrowedBooksCount = 1,
        Profile = new ReaderProfileModel
        {
            Id = Guid.NewGuid(),
            Address = "Полтава, вул. Соборності, 1",
            PhoneNumber = "+380501112233",
            RegisteredAt = DateTime.UtcNow
        }
    };
    reader.Profile.ReaderId = reader.Id;
    await readers.AddAsync(reader);

    var librarian = new LibrarianModel
    {
        Id = Guid.NewGuid(),
        FirstName = "Олена",
        LastName = "Коваль",
        BirthDate = new DateTime(1985, 1, 1),
        EmployeeCode = "EMP-HEAD",
        Department = "Administration",
        Salary = 25000m
    };
    await librarians.AddAsync(librarian);
    await context.SaveChangesAsync();

    var kobzar = new Book("Кобзар", "978-966-03-0001-1", 320, 1840, 250m, 4) { AuthorId = author.Id };
    var haidamaky = new Book("Гайдамаки", "978-966-03-0004-2", 210, 1841, 190m, 2) { AuthorId = author.Id };
    await books.CreateAsync(kobzar);
    await books.CreateAsync(haidamaky);

    var kobzarModel = await context.Books.Include(book => book.Genres).FirstAsync(book => book.Id == kobzar.Id);
    kobzarModel.Genres.Add(poetry);
    var haidamakyModel = await context.Books.Include(book => book.Genres).FirstAsync(book => book.Id == haidamaky.Id);
    haidamakyModel.Genres.Add(poetry);
    haidamakyModel.Genres.Add(prose);

    await loans.AddAsync(new LoanModel
    {
        Id = Guid.NewGuid(),
        ReaderId = reader.Id,
        BookId = kobzar.Id,
        BorrowedAt = DateTime.UtcNow
    });
    await context.SaveChangesAsync();
}

Console.WriteLine();
Console.WriteLine("Книги з бази даних:");
foreach (var book in await books.ReadAllAsync())
{
    Console.WriteLine($"- {book.GetShortInfo()} | AuthorId={book.AuthorId}");
}

var first = (await books.ReadAllAsync()).First();
first.Price += 10m;
await books.UpdateAsync(first);
var updated = await books.ReadAsync(first.Id);
Console.WriteLine($"Оновлена ціна книги \"{updated.Title}\": {updated.Price:0.00} грн");

var page = await books.ReadAllAsync(1, 1);
Console.WriteLine($"Пагінація, сторінка 1 розміром 1: {page.Count()} запис(ів)");

Console.WriteLine();
Console.WriteLine("Зв'язки в базі:");
Console.WriteLine($"Авторів: {await context.Authors.CountAsync()}");
Console.WriteLine($"Читачів: {await context.Readers.CountAsync()}");
Console.WriteLine($"Профілів читачів (1:1): {await context.ReaderProfiles.CountAsync()}");
Console.WriteLine($"Видач (1:N): {await context.Loans.CountAsync()}");
Console.WriteLine($"Жанрів: {await context.Genres.CountAsync()}");
Console.WriteLine($"Зв'язків книга-жанр (M:N): {await context.Books.SelectMany(book => book.Genres).CountAsync()}");

using (var nosql = new LiteDbBookRepository(nosqlPath))
{
    var existing = (await nosql.GetAllAsync()).ToList();
    if (existing.Count == 0)
    {
        foreach (var book in await books.ReadAllAsync())
        {
            await nosql.AddAsync(new BookDocument
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                PageCount = book.PageCount,
                PublicationYear = book.PublicationYear,
                Price = book.Price,
                AvailableCopies = book.AvailableCopies,
                AuthorId = book.AuthorId
            });
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Документи LiteDB ({nosqlPath}):");
    foreach (var document in await nosql.GetAllAsync())
    {
        Console.WriteLine($"- {document.Title} | {document.Isbn} | {document.Price:0.00} грн");
    }
}

static string FindLabRoot()
{
    var current = new DirectoryInfo(AppContext.BaseDirectory);
    while (current is not null)
    {
        if (File.Exists(Path.Combine(current.FullName, "Library.sln")))
        {
            return current.FullName;
        }

        current = current.Parent;
    }

    return Directory.GetCurrentDirectory();
}
