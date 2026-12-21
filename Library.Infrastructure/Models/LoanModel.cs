namespace Library.Infrastructure.Models;

public class LoanModel
{
    public Guid Id { get; set; }
    public Guid ReaderId { get; set; }
    public Guid BookId { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public ReaderModel? Reader { get; set; }
    public BookModel? Book { get; set; }
}
