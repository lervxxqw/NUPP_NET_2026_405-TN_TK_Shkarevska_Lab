namespace Library.Infrastructure.Models;

public class BookModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public int PublicationYear { get; set; }
    public decimal Price { get; set; }
    public int AvailableCopies { get; set; }
    public Guid AuthorId { get; set; }
    public AuthorModel? Author { get; set; }
    public ICollection<LoanModel> Loans { get; set; } = new List<LoanModel>();
    public ICollection<GenreModel> Genres { get; set; } = new List<GenreModel>();
}
