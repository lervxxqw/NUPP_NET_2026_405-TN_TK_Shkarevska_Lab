namespace Library.REST.Models;

public class AuthorUpdateRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int PublishedBooksCount { get; set; }
}
