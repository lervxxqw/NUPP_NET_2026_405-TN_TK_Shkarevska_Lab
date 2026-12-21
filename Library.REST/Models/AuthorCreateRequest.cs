namespace Library.REST.Models;

public class AuthorCreateRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int PublishedBooksCount { get; set; }
}
