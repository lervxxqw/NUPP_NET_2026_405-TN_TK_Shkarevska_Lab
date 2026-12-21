namespace Library.Common.Models;

public class Reader : Person
{
    public string LibraryCardNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int BorrowedBooksCount { get; set; }

    // делегат
    public delegate void BookBorrowedHandler(Reader reader, Book book);

    // подія
    public event BookBorrowedHandler? BookBorrowed;

    // конструктор
    public Reader()
    {
    }

    // конструктор
    public Reader(string firstName, string lastName, DateTime birthDate, string libraryCardNumber, string email)
        : base(firstName, lastName, birthDate)
    {
        LibraryCardNumber = libraryCardNumber;
        Email = email;
    }

    // метод
    public void BorrowBook(Book book)
    {
        if (book.AvailableCopies <= 0)
        {
            throw new InvalidOperationException($"Книга \"{book.Title}\" зараз недоступна.");
        }

        book.AvailableCopies--;
        BorrowedBooksCount++;
        BookBorrowed?.Invoke(this, book);
    }

    // метод
    public void ReturnBook(Book book)
    {
        book.AvailableCopies++;
        if (BorrowedBooksCount > 0)
        {
            BorrowedBooksCount--;
        }
    }

    // статичний метод
    public static Reader CreateNew()
    {
        var random = Random.Shared;
        string[] firstNames = ["Валерія", "Ірина", "Назар", "Дарина", "Олег"];
        string[] lastNames = ["Шкаревська", "Лисенко", "Кравченко", "Савченко"];

        return new Reader(
            firstNames[random.Next(firstNames.Length)],
            lastNames[random.Next(lastNames.Length)],
            new DateTime(random.Next(1980, 2008), random.Next(1, 13), random.Next(1, 28)),
            $"LIB-{random.Next(1000, 9999)}",
            $"reader{random.Next(1000, 9999)}@library.local");
    }
}
