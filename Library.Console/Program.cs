using Library.Common.Extensions;
using Library.Common.Models;
using Library.Common.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var books = new InMemoryCrudService<Book>();
var readers = new InMemoryCrudService<Reader>();
var authors = new InMemoryCrudService<Author>();

var kobzar = new Book("Кобзар", "978-966-03-0001-1", 320, 1840, 250m, 4);
var shadows = new Book("Тіні забутих предків", "978-966-03-0002-8", 180, 1911, 180m, 2);
var modern = new Book("Інтернат", "978-966-03-0003-5", 240, 2017, 320m, 3);

books.Create(kobzar);
books.Create(shadows);
books.Create(modern);

var reader = new Reader("Валерія", "Шкаревська", new DateTime(2005, 4, 12), "LIB-1001", "reader@example.com");
reader.BookBorrowed += (currentReader, book) =>
{
    Console.WriteLine($"Подія: читач {currentReader.GetFullName()} взяв книгу \"{book.Title}\".");
};

readers.Create(reader);

var author = new Author("Тарас", "Шевченко", "Україна", 1);
authors.Create(author);

var librarian = Librarian.CreateHeadLibrarian("Олена", "Коваль");
librarian.RegisterReader(reader);

Console.WriteLine("=== Лабораторна робота №1. Бібліотека ===");
Console.WriteLine($"Створено осіб: {Person.GetCreatedPersonsCount()}");
Console.WriteLine($"Бібліотекар: {librarian.GetFullName()}, відділ {librarian.Department}");
Console.WriteLine($"Вік читача: {reader.GetAge()}");
Console.WriteLine();

Console.WriteLine("Книги після створення:");
PrintBooks(books.ReadAll());

var loadedBook = books.Read(kobzar.Id);
Console.WriteLine($"Прочитано за Id: {loadedBook.GetShortInfo()}");
Console.WriteLine($"Метод розширення: {loadedBook.FormatCatalogLine()}");
Console.WriteLine();

reader.BorrowBook(loadedBook);
books.Update(loadedBook);
readers.Update(reader);

loadedBook.Price = 275m;
books.Update(loadedBook);
Console.WriteLine("Після оновлення ціни Кобзаря та видачі книги:");
PrintBooks(books.ReadAll());

books.Remove(modern);
Console.WriteLine("Після видалення книги Інтернат:");
PrintBooks(books.ReadAll());

var dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
var booksFile = Path.Combine(dataDirectory, "books.json");
books.Save(booksFile);
Console.WriteLine($"Колекцію книг збережено у файл: {booksFile}");

var restoredBooks = new InMemoryCrudService<Book>();
restoredBooks.Load(booksFile);
Console.WriteLine("Книги після завантаження з файлу:");
PrintBooks(restoredBooks.ReadAll());

Console.WriteLine();
Console.WriteLine("Автори:");
foreach (var item in authors.ReadAll())
{
    Console.WriteLine($"- {item.GetFullName()} ({item.Country}), книг: {item.PublishedBooksCount}");
}

Console.WriteLine("Читачі:");
foreach (var item in readers.ReadAll())
{
    Console.WriteLine($"- {item.GetFullName()}, квиток {item.LibraryCardNumber}, взято книг: {item.BorrowedBooksCount}");
}

static void PrintBooks(IEnumerable<Book> items)
{
    foreach (var book in items)
    {
        Console.WriteLine($"- {book.FormatCatalogLine()} | {book.Price:0.00} грн");
    }

    Console.WriteLine();
}
