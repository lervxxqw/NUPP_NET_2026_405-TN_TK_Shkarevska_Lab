namespace Library.Common.Models;

public class Book : IEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public int PublicationYear { get; set; }
    public decimal Price { get; set; }
    public int AvailableCopies { get; set; }
    public Guid AuthorId { get; set; }

    // конструктор
    public Book()
    {
        Id = Guid.NewGuid();
    }

    // конструктор
    public Book(string title, string isbn, int pageCount, int publicationYear, decimal price, int availableCopies)
        : this()
    {
        Title = title;
        Isbn = isbn;
        PageCount = pageCount;
        PublicationYear = publicationYear;
        Price = price;
        AvailableCopies = availableCopies;
    }

    // метод
    public bool IsAvailable()
    {
        return AvailableCopies > 0;
    }

    // метод
    public string GetShortInfo()
    {
        return $"{Title} ({PublicationYear}), {PageCount} стор., {Price:0.00} грн";
    }

    // статичний метод
    public static Book CreateNew()
    {
        var random = Random.Shared;
        return new Book(
            $"Книга-{random.Next(1000, 9999)}",
            $"978-966-{random.Next(10, 99)}-{random.Next(1000, 9999)}-{random.Next(0, 9)}",
            random.Next(80, 900),
            random.Next(1900, 2026),
            random.Next(50, 950),
            random.Next(1, 12));
    }
}
