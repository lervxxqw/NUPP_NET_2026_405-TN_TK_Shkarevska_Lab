namespace Library.Nosql;

public class BookDocument
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public int PublicationYear { get; set; }
    public decimal Price { get; set; }
    public int AvailableCopies { get; set; }
    public Guid AuthorId { get; set; }
}
