namespace Library.Common.Models;

public class Author : IEntity
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int PublishedBooksCount { get; set; }

    // конструктор
    public Author()
    {
        Id = Guid.NewGuid();
    }

    // конструктор
    public Author(string firstName, string lastName, string country, int publishedBooksCount)
        : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Country = country;
        PublishedBooksCount = publishedBooksCount;
    }

    // метод
    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }
}
