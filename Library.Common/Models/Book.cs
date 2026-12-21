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
}
