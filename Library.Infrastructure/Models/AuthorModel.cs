namespace Library.Infrastructure.Models;

public class AuthorModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int PublishedBooksCount { get; set; }
    public ICollection<BookModel> Books { get; set; } = new List<BookModel>();
}
